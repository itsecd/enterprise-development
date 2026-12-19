namespace BeautySalon.Application.Exceptions;

/// <summary>
/// Сущность нельзя удалить, потому что на неё ссылаются записи на приём (в API превращается в ответ 409)
/// </summary>
public class EntityInUseException(string entityName, int id)
    : Exception($"Нельзя удалить: «{entityName}» с идентификатором {id} используется в записях на приём.")
{
    /// <summary>
    /// Название сущности
    /// </summary>
    public string EntityName { get; } = entityName;

    /// <summary>
    /// Идентификатор сущности, которую пытались удалить
    /// </summary>
    public int EntityId { get; } = id;
}
