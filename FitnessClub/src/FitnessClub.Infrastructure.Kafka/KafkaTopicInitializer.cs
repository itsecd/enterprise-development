using Confluent.Kafka;
using Confluent.Kafka.Admin;
using FitnessClub.Infrastructure.Kafka.Configuration;
using Microsoft.Extensions.Logging;
using Polly;
using Polly.Retry;

namespace FitnessClub.Infrastructure.Kafka;

public sealed class KafkaTopicInitializer(
    KafkaConnectionOptions connection,
    KafkaTopicCatalog catalog,
    ILogger<KafkaTopicInitializer> logger)
{
    public async Task InitializeAsync(CancellationToken cancellationToken = default)
    {
        using var adminClient = new AdminClientBuilder(new AdminClientConfig
            {
                BootstrapServers = connection.BootstrapServers
            })
            .Build();
        var topics = catalog.GetAllTopics()
            .Select(topic => new TopicSpecification
            {
                Name = topic.Name,
                NumPartitions = topic.Partitions,
                ReplicationFactor = topic.ReplicationFactor
            })
            .ToArray();
        cancellationToken.ThrowIfCancellationRequested();
        if (logger.IsEnabled(LogLevel.Information))
            logger.LogInformation("Начало инициализации {TopicCount} Kafka-топиков", topics.Length);
        try
        {
            await adminClient.CreateTopicsAsync(topics, new CreateTopicsOptions
            {
                OperationTimeout = TimeSpan.FromSeconds(15),
                RequestTimeout = TimeSpan.FromSeconds(20)
            });
        }
        catch (CreateTopicsException exception)
            when (exception.Results.All(result =>
                result.Error.Code is
                    ErrorCode.NoError or
                    ErrorCode.TopicAlreadyExists))
        {
            logger.LogInformation("Kafka-топики созданы или уже существуют");
        }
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
                        KafkaErrorClassifier.IsTemporaryConnectionError(exception.Error))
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
                    topic.Partitions.Count > 0 &&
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