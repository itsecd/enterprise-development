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

        var bootstrapServers = configuration["Kafka:BootstrapServers"]
            ?? configuration.GetConnectionString("kafka")
            ?? $"{configuration["KAFKA_HOST"] ?? "localhost"}:{configuration["KAFKA_PORT"] ?? "9092"}";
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
