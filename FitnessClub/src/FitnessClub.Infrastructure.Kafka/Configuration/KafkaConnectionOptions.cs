namespace FitnessClub.Infrastructure.Kafka.Configuration;

public sealed record KafkaConnectionOptions(
    string BootstrapServers);