namespace TransportCompany.Application.Contracts;

/// <summary>
/// Ответ API с идентификатором сущности
/// </summary>
public interface IEntityResponse
{
    /// <summary>
    /// Уникальный идентификатор
    /// </summary>
    public int Id { get; }
}