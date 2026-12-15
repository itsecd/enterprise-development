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

        return new KafkaConnectionOptions(
            RequireValue(
                bootstrapServers,
                "Kafka BootstrapServers"));
    }

    public static KafkaProducerOptions LoadProducer(
        IConfiguration configuration)
    {
        var timeout = ReadInt(
            configuration["Kafka:Producer:MessageTimeoutMs"],
            30_000,
            "MessageTimeoutMs",
            minimum: 1);

        return new KafkaProducerOptions(timeout);
    }

    public static KafkaTopicCatalog LoadCatalog(
        IConfiguration configuration)
    {
        var streams = configuration
            .GetSection("Kafka:Streams")
            .GetChildren()
            .ToDictionary(
                section => section.Key,
                LoadStream,
                StringComparer.OrdinalIgnoreCase);

        if (streams.Count == 0)
        {
            throw new InvalidOperationException(
                "Не настроено ни одного потока Kafka.");
        }

        var catalog = new KafkaTopicCatalog(streams);

        var topics = catalog.GetAllTopics()
            .Select(topic => topic.Name)
            .ToArray();

        if (topics.Distinct(StringComparer.Ordinal).Count()
            != topics.Length)
        {
            throw new InvalidOperationException(
                "Имена Kafka-топиков должны быть уникальными.");
        }

        return catalog;
    }

    private static KafkaStreamOptions LoadStream(
        IConfigurationSection section)
    {
        var consumer = section.GetSection("Consumer");

        return new KafkaStreamOptions(
            Main: LoadTopic(section.GetSection("Main")),
            Retry: LoadTopic(section.GetSection("Retry")),
            DeadLetter: LoadTopic(
                section.GetSection("DeadLetter")),

            Consumer: new KafkaConsumerOptions(
                RequireValue(
                    consumer["GroupId"],
                    $"{consumer.Path}:GroupId"),

                ReadInt(
                    consumer["MaxRetries"],
                    3,
                    $"{consumer.Path}:MaxRetries",
                    minimum: 0)));
    }

    private static KafkaTopicOptions LoadTopic(
        IConfigurationSection section)
    {
        var name = RequireValue(
            section["Name"],
            $"{section.Path}:Name");

        var partitions = ReadInt(
            section["Partitions"],
            1,
            $"{section.Path}:Partitions",
            minimum: 1);

        var replicationFactor = ReadInt(
            section["ReplicationFactor"],
            1,
            $"{section.Path}:ReplicationFactor",
            minimum: 1,
            maximum: short.MaxValue);

        return new KafkaTopicOptions(
            name,
            partitions,
            (short)replicationFactor);
    }

    private static int ReadInt(
        string? value,
        int defaultValue,
        string name,
        int minimum,
        int maximum = int.MaxValue)
    {
        if (value is null)
        {
            return defaultValue;
        }

        if (!int.TryParse(value, out var result) ||
            result < minimum ||
            result > maximum)
        {
            throw new InvalidOperationException(
                $"Некорректное значение настройки {name}: {value}");
        }

        return result;
    }

    private static string RequireValue(
        string? value,
        string name)
    {
        return string.IsNullOrWhiteSpace(value)
            ? throw new InvalidOperationException(
                $"{name} не настроен.")
            : value;
    }
}