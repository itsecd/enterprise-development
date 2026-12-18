namespace FitnessClub.Infrastructure.PostgreSql;

/// <summary>
/// Отметка о сохранении занятия из сообщения Kafka.
/// </summary>
/// <param name="Id">Уникальный идентификатор сообщения.</param>
public sealed record ProcessedMessage(string Id);
