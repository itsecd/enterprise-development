namespace FitnessGym.Infrastructure.PostgreSql.Entities;

/// <summary>
/// Квитанция обработки RabbitMQ-сообщения, сохраняемая в одной транзакции с его данными.
/// </summary>
public sealed class ProcessedGenerationBatch
{
    public Guid Id { get; set; }
    public DateTime ProcessedAt { get; set; }
}
