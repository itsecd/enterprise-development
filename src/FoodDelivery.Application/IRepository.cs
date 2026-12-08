namespace FoodDelivery.Application;

/// <summary>
/// Операции с коллекцией сущностей.
/// </summary>
/// <typeparam name="T">Тип сущности.</typeparam>
public interface IRepository<T> where T : class
{
    /// <summary>
    /// Получает все сущности.
    /// </summary>
    IReadOnlyList<T> GetAll();

    /// <summary>
    /// Находит сущность по идентификатору.
    /// </summary>
    /// <param name="id">Идентификатор искомой сущности.</param>
    T? GetById(int id);

    /// <summary>
    /// Добавляет сущность.
    /// </summary>
    /// <param name="entity">Добавляемая сущность.</param>
    T Add(T entity);

    /// <summary>
    /// Заменяет сущность.
    /// </summary>
    /// <param name="id">Идентификатор заменяемой сущности.</param>
    /// <param name="entity">Новые данные сущности.</param>
    bool Update(int id, T entity);

    /// <summary>
    /// Удаляет сущность.
    /// </summary>
    /// <param name="id">Идентификатор удаляемой сущности.</param>
    bool Delete(int id);
}
