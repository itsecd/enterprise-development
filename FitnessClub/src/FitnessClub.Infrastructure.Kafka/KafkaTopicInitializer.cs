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
    private readonly KafkaOptions _settings = options.Value;

    public async Task InitializeAsync(CancellationToken cancellationToken = default)
    {
        using var admin = CreateAdminClient();
        var topics = CreateTopicSpecifications();
        var retry = CreateRetryPipeline();

        await retry.ExecuteAsync(token => CreateTopicsAsync(admin, topics, token), cancellationToken);
        await retry.ExecuteAsync(token => WaitForTopicsAsync(admin, topics, token), cancellationToken);
        logger.LogInformation("Топики {Main} и {Dlt} готовы", _settings.BookingTopic, _settings.DeadLetterTopic);
    }

    private IAdminClient CreateAdminClient()
    {
        var address = configuration.GetConnectionString("kafka");
        if (string.IsNullOrWhiteSpace(address))
            throw new InvalidOperationException("Не настроено подключение к Kafka.");

        return new AdminClientBuilder(new AdminClientConfig { BootstrapServers = address }).Build();
    }

    private TopicSpecification[] CreateTopicSpecifications() =>
        new[] { _settings.BookingTopic, _settings.DeadLetterTopic }
            .Select(name => new TopicSpecification
            {
                Name = name,
                NumPartitions = _settings.Partitions,
                ReplicationFactor = _settings.ReplicationFactor
            }).ToArray();

    private static async ValueTask CreateTopicsAsync(
        IAdminClient admin, TopicSpecification[] topics, CancellationToken token)
    {
        try
        {
            await admin.CreateTopicsAsync(topics, new CreateTopicsOptions
            {
                OperationTimeout = TimeSpan.FromSeconds(15),
                RequestTimeout = TimeSpan.FromSeconds(20)
            }).WaitAsync(token);
        }
        catch (CreateTopicsException batch) when (batch.Results.All(r => Created(r.Error)))
        {
            // Повторный запуск инициализатора оставляет существующие топики без изменений.
        }
    }

    private static ValueTask WaitForTopicsAsync(
        IAdminClient admin, TopicSpecification[] topics, CancellationToken token)
    {
        token.ThrowIfCancellationRequested();
        var metadata = admin.GetMetadata(TimeSpan.FromSeconds(3));
        foreach (var expected in topics)
        {
            var topic = metadata.Topics.FirstOrDefault(t => t.Topic == expected.Name);
            if (topic is null || topic.Error.IsError || topic.Partitions.Count < expected.NumPartitions ||
                topic.Partitions.Any(p => p.Error.IsError || p.Leader < 0))
            {
                throw new TimeoutException($"Топик {expected.Name} ещё не готов.");
            }
        }
        return ValueTask.CompletedTask;
    }

    private static bool Created(Error error) =>
        error.Code is ErrorCode.NoError or ErrorCode.TopicAlreadyExists;

    private ResiliencePipeline CreateRetryPipeline() =>
        new ResiliencePipelineBuilder().AddRetry(new RetryStrategyOptions
        {
            MaxRetryAttempts = 6,
            Delay = TimeSpan.FromSeconds(1),
            ShouldHandle = new PredicateBuilder()
                .Handle<TimeoutException>()
                .Handle<KafkaException>(e => e is CreateTopicsException batch
                    ? batch.Results.All(r => Created(r.Error) || KafkaErrorClassifier.IsTransient(r.Error))
                    : KafkaErrorClassifier.IsTransient(e.Error)),
            OnRetry = args =>
            {
                logger.LogWarning(args.Outcome.Exception, "Повтор инициализации Kafka {Attempt}", args.AttemptNumber + 1);
                return ValueTask.CompletedTask;
            }
        }).Build();
}
