namespace VetClinic.Domain.Entities;

/// <summary>
/// Отметка о контракте, который уже был обработан консьюмером
/// </summary>
public sealed class ProcessedContract
{
    /// <summary>
    /// Идентификатор контракта на стороне генератора
    /// </summary>
    public Guid ExternalId { get; set; }

    /// <summary>
    /// Когда контракт был обработан
    /// </summary>
    public DateTime ProcessedAt { get; set; }
}
