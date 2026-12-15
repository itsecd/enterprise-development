using Microsoft.Extensions.Configuration;

namespace FitnessClub.Infrastructure.Kafka.Configuration;

internal static class KafkaConfigurationLoader
{
    public static KafkaConnectionOptions LoadConnection(
        IConfiguration configuration)
    {
        var bootstrapServers =
            configuration.GetConnectionString("kafka")
            ?? configuration["Kafka:BootstrapServers"];
        if (string.IsNullOrWhiteSpace(bootstrapServers))
            throw new InvalidOperationException("Kafka BootstrapServers не настроен.");
        return new KafkaConnectionOptions(bootstrapServers);
    }

    public static KafkaProducerOptions LoadProducer(
        IConfiguration configuration)
    {
        var options = configuration
            .GetSection("Kafka:Producer")
            .Get<KafkaProducerOptions>()
            ?? new KafkaProducerOptions();

        if (options.MessageTimeoutMs <= 0)
            throw new InvalidOperationException("MessageTimeoutMs должен быть больше нуля.");

        return options;
    }

    public static KafkaTopicCatalog LoadCatalog(
        IConfiguration configuration)
    {
        var streams = configuration
            .GetSection("Kafka:Streams")
            .GetChildren()
            .ToDictionary(
                section => section.Key,
                section => section.Get<KafkaStreamOptions>()
                    ?? throw new InvalidOperationException($"Не настроен поток {section.Key}."),
                StringComparer.OrdinalIgnoreCase);

        if (streams.Count == 0)
            throw new InvalidOperationException("Не настроено ни одного потока Kafka.");
        foreach (var stream in streams.Values)
        {
            ValidateStream(stream);
        }
        var catalog = new KafkaTopicCatalog(streams);
        var names = catalog.GetAllTopics()
            .Select(topic => topic.Name)
            .ToArray();
        if (names.Distinct().Count() != names.Length)
            throw new InvalidOperationException("Имена Kafka-топиков должны быть уникальными.");
        return catalog;
    }

    private static void ValidateStream(KafkaStreamOptions stream)
    {
        if (stream.Main is null ||
            stream.Retry is null ||
            stream.DeadLetter is null ||
            stream.Consumer is null)
        {
            throw new InvalidOperationException("Конфигурация потока Kafka неполная.");
        }
        if (string.IsNullOrWhiteSpace(stream.Consumer.GroupId))
            throw new InvalidOperationException("Не указан Consumer GroupId.");
        if (stream.Consumer.MaxRetries < 0)
            throw new InvalidOperationException("MaxRetries не может быть отрицательным.");
        foreach (var topic in new[]
        {
            stream.Main,
            stream.Retry,
            stream.DeadLetter
        })
        {
            if (string.IsNullOrWhiteSpace(topic.Name) ||
                topic.Partitions <= 0 ||
                topic.ReplicationFactor <= 0)
            {
                throw new InvalidOperationException($"Некорректная конфигурация топика {topic.Name}.");
            }
        }
    }
}