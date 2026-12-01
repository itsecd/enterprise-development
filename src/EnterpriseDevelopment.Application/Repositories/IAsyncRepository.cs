namespace EnterpriseDevelopment.Application.Repositories;

/// <summary>
/// Общий интерфейс асинхронного репозитория
/// </summary>
/// <typeparam name="T">Тип сущности</typeparam>
public interface IAsyncRepository<T> where T : class
{
    /// <summary>
    /// Асинхронно получает все сущности
    /// </summary>
    /// <returns>Коллекция сущностей</returns>
    public Task<List<T>> GetAllAsync();

    /// <summary>
    /// Асинхронно получает сущность по идентификатору
    /// </summary>
    /// <param name="id">Идентификатор сущности</param>
    /// <returns>Найденная сущность или null</returns>
    public Task<T?> GetByIdAsync(int id);

    /// <summary>
    /// Асинхронно добавляет новую сущность
    /// </summary>
    /// <param name="entity">Добавляемая сущность</param>
    /// <returns>Добавленная сущность</returns>
    public Task<T> AddAsync(T entity);

    /// <summary>
    /// Асинхронно обновляет существующую сущность
    /// </summary>
    /// <param name="entity">Обновляемая сущность</param>
    public Task UpdateAsync(T entity);

    /// <summary>
    /// Асинхронно удаляет существующую сущность
    /// </summary>
    /// <param name="entity">Удаляемая сущность</param>
    public Task DeleteAsync(T entity);
}
