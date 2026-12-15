using System.Diagnostics;
using Confluent.Kafka;
using Confluent.Kafka.Admin;
using FitnessClub.Infrastructure.Kafka.Configuration;
using Microsoft.Extensions.Logging;

namespace FitnessClub.Infrastructure.Kafka;

public sealed class KafkaTopicInitializer(
    KafkaConnectionOptions connection,
    KafkaTopicCatalog catalog,
    ILogger<KafkaTopicInitializer> logger)
{
    public async Task InitializeAsync(
        CancellationToken cancellationToken = default)
    {
        using var adminClient =
            new AdminClientBuilder(
                KafkaClientConfigFactory.CreateAdmin(connection))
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
            logger.LogInformation(
                "Начало инициализации {TopicCount} Kafka-топиков",
                topics.Length);

        try
        {
            await adminClient.CreateTopicsAsync(
                topics,
                new CreateTopicsOptions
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
            logger.LogInformation(
                "Kafka-топики созданы или уже существуют");
        }

        await WaitForTopicsAsync(
            adminClient,
            [.. topics.Select(topic => topic.Name)],
            cancellationToken);

        logger.LogInformation(
            "Инициализация Kafka успешно завершена");
    }

    private async Task WaitForTopicsAsync(
        IAdminClient adminClient,
        string[] topicNames,
        CancellationToken cancellationToken)
    {
        var timeout = TimeSpan.FromSeconds(30);
        var stopwatch = Stopwatch.StartNew();

        while (stopwatch.Elapsed < timeout)
        {
            cancellationToken.ThrowIfCancellationRequested();

            try
            {
                var metadata = adminClient.GetMetadata(
                    TimeSpan.FromSeconds(3));
                var allTopicsReady = topicNames.All(topicName =>
                    metadata.Topics.Any(topic =>
                        topic.Topic == topicName &&
                        !topic.Error.IsError &&
                        topic.Partitions.Count > 0 &&
                        topic.Partitions.All(partition =>
                            !partition.Error.IsError &&
                            partition.Leader >= 0)));

                if (allTopicsReady)
                {
                    foreach (var topicName in topicNames)
                    {
                        if (logger.IsEnabled(LogLevel.Information))
                            logger.LogInformation(
                                "Kafka-топик {Topic} готов к работе",
                                topicName);
                    }
                    return;
                }
            }
            catch (KafkaException exception)
                when (!exception.Error.IsFatal &&
                      exception.Error.Code is
                          ErrorCode.Local_TimedOut or
                          ErrorCode.Local_Transport or
                          ErrorCode.Local_AllBrokersDown)
            {
                logger.LogWarning(
                    exception,
                    "Метаданные Kafka временно недоступны");
            }

            await Task.Delay(
                TimeSpan.FromSeconds(1),
                cancellationToken);
        }

        throw new TimeoutException(
            "Не удалось дождаться готовности Kafka-топиков.");
    }
}