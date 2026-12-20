using Confluent.Kafka;
using Confluent.Kafka.Admin;
using FitnessClub.Infrastructure.Kafka.Configuration;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Polly;
using Polly.Retry;

namespace FitnessClub.Infrastructure.Kafka;

public sealed class KafkaTopicInitializer(
    IConfiguration configuration,
    IOptions<KafkaOptions> options,
    ILogger<KafkaTopicInitializer> logger)
{
    public async Task InitializeAsync(CancellationToken cancellationToken = default)
    {
        var bootstrapServers = configuration.GetConnectionString("kafka");
        if (string.IsNullOrWhiteSpace(bootstrapServers))
            throw new InvalidOperationException("Не настроено подключение к Kafka.");

        using var adminClient = new AdminClientBuilder(new AdminClientConfig
        {
            BootstrapServers = bootstrapServers
        })
            .Build();
        var settings = options.Value;
        var topics = new[] { settings.BookingTopic, settings.DeadLetterTopic }
            .Select(name => new TopicSpecification
            {
                Name = name,
                NumPartitions = settings.Partitions,
                ReplicationFactor = settings.ReplicationFactor
            }).ToArray();
        cancellationToken.ThrowIfCancellationRequested();
        if (logger.IsEnabled(LogLevel.Information))
            logger.LogInformation("Начало инициализации {TopicCount} Kafka-топиков", topics.Length);
        var createPipeline = new ResiliencePipelineBuilder()
            .AddRetry(new RetryStrategyOptions
            {
                MaxRetryAttempts = 6,
                Delay = TimeSpan.FromSeconds(1),
                ShouldHandle = new PredicateBuilder()
                    .Handle<KafkaException>(KafkaErrorClassifier.CanRetryCreation),
                OnRetry = args =>
                {
                    logger.LogWarning(args.Outcome.Exception,
                        "Не удалось создать Kafka-топики. Попытка {Attempt}",
                        args.AttemptNumber + 1);
                    return ValueTask.CompletedTask;
                }
            })
            .Build();
        await createPipeline.ExecuteAsync(async token =>
        {
            try
            {
                await adminClient.CreateTopicsAsync(topics, new CreateTopicsOptions
                {
                    OperationTimeout = TimeSpan.FromSeconds(15),
                    RequestTimeout = TimeSpan.FromSeconds(20)
                }).WaitAsync(token);
            }
            catch (CreateTopicsException exception) when (exception.Results.All(result =>
                result.Error.Code is ErrorCode.NoError or ErrorCode.TopicAlreadyExists))
            {
                logger.LogInformation("Kafka-топики созданы или уже существуют");
            }
        }, cancellationToken);
        await WaitForTopicsAsync(adminClient, [.. topics.Select(topic => topic.Name)], cancellationToken);
        logger.LogInformation("Инициализация Kafka успешно завершена");
    }

    private async Task WaitForTopicsAsync(
        IAdminClient adminClient,
        string[] topicNames,
        CancellationToken cancellationToken)
    {
        var pipeline = new ResiliencePipelineBuilder<bool>()
            .AddRetry(new RetryStrategyOptions<bool>
            {
                MaxRetryAttempts = 6,
                Delay = TimeSpan.FromSeconds(1),
                ShouldHandle = new PredicateBuilder<bool>()
                    .Handle<KafkaException>(exception =>
                        KafkaErrorClassifier.IsTransient(exception.Error))
                    .HandleResult(ready => !ready),
                OnRetry = args =>
                {
                    logger.LogWarning(
                        args.Outcome.Exception,
                        "Kafka-топики пока не готовы. Повторная попытка {Attempt}",
                        args.AttemptNumber + 1);
                    return ValueTask.CompletedTask;
                }
            })
            .Build();
        var ready = await pipeline.ExecuteAsync(token =>
        {
            token.ThrowIfCancellationRequested();
            var metadata = adminClient.GetMetadata(TimeSpan.FromSeconds(3));
            var allTopicsReady = topicNames.All(topicName =>
                metadata.Topics.Any(topic =>
                    topic.Topic == topicName &&
                    !topic.Error.IsError &&
                    topic.Partitions.Count >= options.Value.Partitions &&
                    topic.Partitions.All(partition =>
                        !partition.Error.IsError &&
                        partition.Leader >= 0)));
            return ValueTask.FromResult(allTopicsReady);
        }, cancellationToken);
        if (!ready)
            throw new TimeoutException("Не удалось дождаться готовности Kafka-топиков.");
        foreach (var topicName in topicNames)
            if (logger.IsEnabled(LogLevel.Information))
                logger.LogInformation("Kafka-топик {Topic} готов к работе", topicName);
    }
}
