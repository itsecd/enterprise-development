namespace FitnessClub.Infrastructure.Kafka.Configuration;

public sealed record KafkaProducerOptions(
    int MessageTimeoutMs = 30_000);