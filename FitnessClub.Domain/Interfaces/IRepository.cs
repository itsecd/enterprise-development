
namespace FitnessClub.Domain.Interfaces;

/// <summary>
/// Общий интерфейс репозитория для работы с сущностями.
/// </summary>
/// <typeparam name="T">Тип сущности.</typeparam>
public interface IRepository<T> where T : class
{
    /// <summary>
    /// Получить все сущности.
    /// </summary>
    IReadOnlyList<T> GetAll();

    /// <summary>
    /// Получить сущность по идентификатору.
    /// </summary>
    /// <param name="id">Идентификатор искомой сущности.</param>
    T? GetById(int id);

    /// <summary>
    /// Добавить новую сущность.
    /// </summary>
    /// <param name="entity">Добавляемая сущность.</param>
    T Add(T entity);

    /// <summary>
    /// Обновить существующую сущность.
    /// </summary>
    /// <param name="id">Идентификатор обновляемой сущности.</param>
    /// <param name="entity">Новые данные сущности.</param>
    bool Update(int id, T entity);

    /// <summary>
    /// Удалить сущность по идентификатору.
    /// </summary>
    /// <param name="id">Идентификатор удаляемой сущности.</param>
    bool Delete(int id);
}
