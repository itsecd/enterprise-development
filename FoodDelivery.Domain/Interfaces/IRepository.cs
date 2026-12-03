namespace FoodDelivery.Domain.Interfaces;

/// <summary>
/// Интерфейс репозитория для выполнения CRUD-операций над сущностями
/// </summary>
public interface IRepository<TEntity, TKey>
    where TEntity : class
    where TKey : struct
{
    /// <summary>
    /// Создание новой сущности
    /// </summary>
    public Task<TEntity> Create(TEntity entity);

    /// <summary>
    /// Получение сущности по идентификатору
    /// </summary>
    public Task<TEntity?> Read(TKey entityId);

    /// <summary>
    /// Получение списка всех сущностей
    /// </summary>
    public Task<IList<TEntity>> ReadAll();

    /// <summary>
    /// Обновление существующей сущности
    /// </summary>
    public Task<TEntity> Update(TEntity entity);

    /// <summary>
    /// Удаление сущности по идентификатору
    /// </summary>
    public Task<bool> Delete(TKey entityId);
}
