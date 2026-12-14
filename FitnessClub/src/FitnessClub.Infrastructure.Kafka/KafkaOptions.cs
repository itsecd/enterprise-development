using FitnessClub.Contracts.Messaging;
using Microsoft.Extensions.Configuration;

namespace FitnessClub.Infrastructure.Kafka;

public sealed record KafkaOptions(
    string BootstrapServers,
    string Topic,
    string GroupId)
{
    public static KafkaOptions FromConfiguration(IConfiguration configuration)
    {
        ArgumentNullException.ThrowIfNull(configuration);

        var bootstrapServers =
            configuration.GetConnectionString("kafka")
            ?? configuration["Kafka:BootstrapServers"]
            ?? throw new InvalidOperationException(
                "Не настроено подключение к Kafka.");
        var topic = configuration["Kafka:Topic"] ?? KafkaTopics.Bookings;
        var groupId = configuration["Kafka:GroupId"] ?? KafkaConsumerGroups.BookingEvents;

        return new KafkaOptions(
            RequireValue(bootstrapServers, "Kafka bootstrap servers"),
            RequireValue(topic, "Kafka topic"),
            RequireValue(groupId, "Kafka consumer group id"));
    }

    private static string RequireValue(string value, string name) =>
        string.IsNullOrWhiteSpace(value)
            ? throw new InvalidOperationException($"{name} не настроен.")
            : value;
}
