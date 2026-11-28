namespace TransportCompany.Domain.Common;

/// <summary>
/// Интерфейс для сущностей, обладающих первичным ключом
/// </summary>
public interface IEntity
{
    /// <summary>
    /// Уникальный идентификатор
    /// </summary>
    public int Id { get; set; }
}