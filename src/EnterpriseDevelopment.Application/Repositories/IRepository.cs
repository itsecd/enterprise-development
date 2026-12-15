namespace EnterpriseDevelopment.Application.Repositories;

/// <summary>
/// Общий интерфейс репозитория для хранения и получения сущностей
/// </summary>
/// <typeparam name="T">Тип сущности</typeparam>
public interface IRepository<T> : IAsyncRepository<T> where T : class
{
    /// <summary>
    /// Получает все сущности
    /// </summary>
    /// <returns>Коллекция сущностей</returns>
    public IEnumerable<T> GetAll();

    /// <summary>
    /// Получает сущность по идентификатору
    /// </summary>
    /// <param name="id">Идентификатор сущности</param>
    /// <returns>Найденная сущность или null</returns>
    public T? GetById(int id);

    /// <summary>
    /// Добавляет новую сущность
    /// </summary>
    /// <param name="entity">Добавляемая сущность</param>
    /// <returns>Добавленная сущность</returns>
    public T Add(T entity);

    /// <summary>
    /// Обновляет существующую сущность
    /// </summary>
    /// <param name="entity">Обновляемая сущность</param>
    public void Update(T entity);

    /// <summary>
    /// Удаляет существующую сущность
    /// </summary>
    /// <param name="entity">Удаляемая сущность</param>
    public void Delete(T entity);
}
