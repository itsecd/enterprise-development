namespace FoodDelivery.Domain.Repositories;

/// <summary>
/// Базовый асинхронный контракт репозитория для работы с доменными сущностями.
/// </summary>
/// <typeparam name="TEntity">Тип доменной сущности.</typeparam>
/// <typeparam name="TKey">Тип идентификатора сущности.</typeparam>
public interface IRepository<TEntity, TKey>
    where TEntity : class
    where TKey : struct
{
    /// <summary>
    /// Асинхронно возвращает все сущности из хранилища.
    /// </summary>
    /// <returns>Коллекция всех сущностей.</returns>
    public Task<IReadOnlyList<TEntity>> GetAllAsync();

    /// <summary>
    /// Асинхронно возвращает сущность по идентификатору или <see langword="null"/>, если сущность не найдена.
    /// </summary>
    /// <param name="id">Идентификатор сущности.</param>
    /// <returns>Найденная сущность или <see langword="null"/>.</returns>
    public Task<TEntity?> GetByIdAsync(TKey id);

    /// <summary>
    /// Асинхронно добавляет новую сущность в хранилище.
    /// </summary>
    /// <param name="entity">Добавляемая сущность.</param>
    /// <returns>Добавленная сущность.</returns>
    public Task<TEntity> AddAsync(TEntity entity);

    /// <summary>
    /// Асинхронно обновляет существующую сущность по идентификатору.
    /// </summary>
    /// <param name="id">Идентификатор обновляемой сущности.</param>
    /// <param name="entity">Обновлённая сущность.</param>
    /// <returns>Обновлённая сущность.</returns>
    public Task<TEntity> UpdateAsync(TKey id, TEntity entity);

    /// <summary>
    /// Асинхронно удаляет сущность по идентификатору.
    /// </summary>
    /// <param name="id">Идентификатор удаляемой сущности.</param>
    /// <returns><see langword="true"/>, если сущность была удалена; иначе <see langword="false"/>.</returns>
    public Task<bool> DeleteAsync(TKey id);
}
