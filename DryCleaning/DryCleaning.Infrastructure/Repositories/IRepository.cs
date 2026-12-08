namespace DryCleaning.Infrastructure.Repositories;

/// <summary>
/// Базовый интерфейс репозитория для CRUD-операций над сущностями
/// </summary>
/// <typeparam name="T">Тип доменной сущности</typeparam>
public interface IRepository<T> where T : class
{
    /// <summary>
    /// Получить все сущности
    /// </summary>
    public IEnumerable<T> GetAll();

    /// <summary>
    /// Получить сущность по идентификатору
    /// </summary>
    public T? GetById(int id);

    /// <summary>
    /// Добавить новую сущность
    /// </summary>
    public void Add(T entity);

    /// <summary>
    /// Обновить существующую сущность
    /// </summary>
    public void Update(T entity);

    /// <summary>
    /// Удалить сущность по идентификатору
    /// </summary>
    public void Delete(int id);
}

