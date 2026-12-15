namespace FitnessClub.Infrastructure.Kafka.Configuration;

public sealed record KafkaConsumerOptions(
    string GroupId,
    int MaxRetries = 3);