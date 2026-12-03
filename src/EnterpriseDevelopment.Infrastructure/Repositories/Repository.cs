using EnterpriseDevelopment.Application.Repositories;

namespace EnterpriseDevelopment.Infrastructure.Repositories;

/// <summary>
/// Базовый репозиторий для хранения и управления сущностями
/// </summary>
/// <typeparam name="T">Тип сущности</typeparam>
public class Repository<T>(
    List<T> items,
    Func<T, int> getId,
    Action<T, int> setId) : IRepository<T> where T : class
{
    /// <summary>
    /// Получает все сущности
    /// </summary>
    /// <returns>Коллекция сущностей</returns>
    public IEnumerable<T> GetAll()
    {
        return items;
    }

    /// <summary>
    /// Получает сущность по идентификатору
    /// </summary>
    /// <param name="id">Идентификатор сущности</param>
    /// <returns>Найденная сущность или null</returns>
    public T? GetById(int id)
    {
        return items.FirstOrDefault(item => getId(item) == id);
    }

    /// <summary>
    /// Добавляет новую сущность в хранилище
    /// </summary>
    /// <param name="entity">Добавляемая сущность</param>
    /// <returns>Добавленная сущность</returns>
    public T Add(T entity)
    {
        var id = items
            .Select(getId)
            .DefaultIfEmpty(0)
            .Max() + 1;

        setId(entity, id);
        items.Add(entity);

        return entity;
    }

    /// <summary>
    /// Обновляет существующую сущность в хранилище
    /// </summary>
    /// <param name="entity">Обновляемая сущность</param>
    public void Update(T entity)
    {
        var id = getId(entity);
        var index = items.FindIndex(item => getId(item) == id);

        if (index < 0)
        {
            throw new KeyNotFoundException("Сущность не найдена");
        }

        items[index] = entity;
    }

    /// <summary>
    /// Удаляет сущность из хранилища
    /// </summary>
    /// <param name="entity">Удаляемая сущность</param>
    public void Delete(T entity)
    {
        var id = getId(entity);
        var existing = GetById(id);

        if (existing is not null)
        {
            items.Remove(existing);
        }
    }

    /// <summary>
    /// Асинхронно получает все сущности
    /// </summary>
    /// <returns>Коллекция сущностей</returns>
    public Task<List<T>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        return Task.FromResult(items.ToList());
    }

    /// <summary>
    /// Асинхронно получает сущность по идентификатору
    /// </summary>
    /// <param name="id">Идентификатор сущности</param>
    /// <returns>Найденная сущность или null</returns>
    public Task<T?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        return Task.FromResult(GetById(id));
    }

    /// <summary>
    /// Асинхронно добавляет новую сущность
    /// </summary>
    /// <param name="entity">Добавляемая сущность</param>
    /// <returns>Добавленная сущность</returns>
    public Task<T> AddAsync(T entity, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        return Task.FromResult(Add(entity));
    }

    /// <summary>
    /// Асинхронно обновляет существующую сущность
    /// </summary>
    /// <param name="entity">Обновляемая сущность</param>
    public Task UpdateAsync(T entity, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        Update(entity);

        return Task.CompletedTask;
    }

    /// <summary>
    /// Асинхронно удаляет существующую сущность
    /// </summary>
    /// <param name="entity">Удаляемая сущность</param>
    public Task DeleteAsync(T entity, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        Delete(entity);

        return Task.CompletedTask;
    }
}
