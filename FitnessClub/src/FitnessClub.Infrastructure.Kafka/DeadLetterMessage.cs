namespace FitnessClub.Infrastructure.Kafka;

/// <summary>Исходная запись Kafka и причина отказа в обработке.</summary>
public sealed record DeadLetterMessage(
    string SourceTopic,
    int Partition,
    long Offset,
    string? Key,
    string? Payload,
    string ErrorType,
    string ErrorMessage,
    DateTime FailedAt);
