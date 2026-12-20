namespace FitnessClub.Infrastructure.Kafka.Configuration;

public sealed class KafkaOptions
{
    public string BookingTopic { get; init; } = "";
    public string DeadLetterTopic { get; init; } = "";
    public string ConsumerGroupId { get; init; } = "";
    public int MaxProcessingRetries { get; init; } = 3;
    public int RetryDelaySeconds { get; init; } = 2;
    public int Partitions { get; init; } = 1;
    public short ReplicationFactor { get; init; } = 1;
}
