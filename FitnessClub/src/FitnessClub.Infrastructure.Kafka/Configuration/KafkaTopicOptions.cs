namespace FitnessClub.Infrastructure.Kafka.Configuration;

public sealed record KafkaTopicOptions(
    string Name,
    int Partitions = 1,
    short ReplicationFactor = 1);