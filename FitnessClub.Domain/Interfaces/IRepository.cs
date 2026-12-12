
namespace FitnessClub.Domain.Interfaces;

/// <summary>
/// Общий интерфейс репозитория для работы с сущностями.
/// </summary>
/// <typeparam name="T">Тип сущности.</typeparam>
public interface IRepository<T> where T : class
{
    /// <summary>
    /// Сформировать запрос на чтение сущностей.
    /// </summary>
    /// <returns>Запрос для выборки сущностей.</returns>
    public IQueryable<T> Query();

    /// <summary>
    /// Получить сущность по идентификатору.
    /// </summary>
    /// <param name="id">Идентификатор искомой сущности.</param>
    /// <returns>Найденная сущность или null, если запись отсутствует.</returns>
    public T? GetById(int id);

    /// <summary>
    /// Добавить новую сущность.
    /// </summary>
    /// <param name="entity">Добавляемая сущность.</param>
    /// <returns>Добавленная сущность с присвоенным идентификатором.</returns>
    public T Add(T entity);

    /// <summary>
    /// Обновить существующую сущность.
    /// </summary>
    /// <param name="id">Идентификатор обновляемой сущности.</param>
    /// <param name="entity">Новые данные сущности.</param>
    /// <returns>true, если запись обновлена; false, если запись отсутствует.</returns>
    public bool Update(int id, T entity);

    /// <summary>
    /// Удалить сущность по идентификатору.
    /// </summary>
    /// <param name="id">Идентификатор удаляемой сущности.</param>
    /// <returns>true, если запись удалена; false, если запись отсутствует.</returns>
    public bool Delete(int id);
}
