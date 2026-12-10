namespace DryCleaning.Infrastructure.Repositories;

/// <summary>
/// Базовый интерфейс репозитория для асинхронных CRUD-операций над сущностями
/// </summary>
/// <typeparam name="T">Тип доменной сущности</typeparam>
public interface IRepository<T> where T : class
{
    /// <summary>
    /// Асинхронно получить все сущности
    /// </summary>
    public Task<IEnumerable<T>> GetAllAsync(CancellationToken ct = default);

    /// <summary>
    /// Асинхронно получить сущность по идентификатору
    /// </summary>
    public Task<T?> GetByIdAsync(int id, CancellationToken ct = default);

    /// <summary>
    /// Асинхронно добавить новую сущность
    /// </summary>
    public Task AddAsync(T entity, CancellationToken ct = default);

    /// <summary>
    /// Асинхронно обновить существующую сущность
    /// </summary>
    public Task UpdateAsync(T entity, CancellationToken ct = default);

    /// <summary>
    /// Асинхронно удалить сущность по идентификатору
    /// </summary>
    public Task DeleteAsync(int id, CancellationToken ct = default);
}
