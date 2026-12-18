using System.Linq.Expressions;

namespace FitnessClub.Domain.Interfaces;

/// <summary>
/// Общий интерфейс репозитория для работы с сущностями.
/// </summary>
/// <typeparam name="T">Тип сущности.</typeparam>
public interface IRepository<T> where T : class
{
    /// <summary>
    /// Выполнить запрос к коллекции сущностей.
    /// </summary>
    /// <typeparam name="TResult">Тип элемента результата.</typeparam>
    /// <param name="query">Функция формирования запроса.</param>
    /// <param name="cancellationToken">Токен отмены операции.</param>
    /// <returns>Список результатов запроса.</returns>
    public Task<IReadOnlyList<TResult>> QueryAsync<TResult>(
        Func<IQueryable<T>, IQueryable<TResult>> query,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Проверить, есть ли сущность, удовлетворяющая условию.
    /// </summary>
    /// <param name="predicate">Условие поиска.</param>
    /// <param name="cancellationToken">Токен отмены операции.</param>
    /// <returns>true, если найдена хотя бы одна сущность.</returns>
    public Task<bool> AnyAsync(Expression<Func<T, bool>> predicate, CancellationToken cancellationToken = default);

    /// <summary>
    /// Получить сущность по идентификатору.
    /// </summary>
    /// <param name="id">Идентификатор искомой сущности.</param>
    /// <param name="cancellationToken">Токен отмены операции.</param>
    /// <returns>Найденная сущность или null, если запись отсутствует.</returns>
    public Task<T?> GetByIdAsync(int id, CancellationToken cancellationToken = default);

    /// <summary>
    /// Получить выбранные поля сущности по идентификатору.
    /// </summary>
    /// <typeparam name="TResult">Тип результата.</typeparam>
    /// <param name="id">Идентификатор искомой сущности.</param>
    /// <param name="selector">Выражение для выбора полей сущности.</param>
    /// <param name="cancellationToken">Токен отмены операции.</param>
    /// <returns>Результат выборки или null, если запись отсутствует.</returns>
    public Task<TResult?> GetByIdAsync<TResult>(
        int id,
        Expression<Func<T, TResult>> selector,
        CancellationToken cancellationToken = default) where TResult : class;

    /// <summary>
    /// Добавить новую сущность.
    /// </summary>
    /// <param name="entity">Добавляемая сущность.</param>
    /// <param name="cancellationToken">Токен отмены операции.</param>
    /// <returns>Добавленная сущность с присвоенным идентификатором.</returns>
    public Task<T> AddAsync(T entity, CancellationToken cancellationToken = default);

    /// <summary>
    /// Обновить существующую сущность.
    /// </summary>
    /// <param name="id">Идентификатор обновляемой сущности.</param>
    /// <param name="entity">Новые данные сущности.</param>
    /// <param name="cancellationToken">Токен отмены операции.</param>
    /// <returns>true, если запись обновлена; false, если запись отсутствует.</returns>
    public Task<bool> UpdateAsync(int id, T entity, CancellationToken cancellationToken = default);

    /// <summary>
    /// Удалить сущность по идентификатору.
    /// </summary>
    /// <param name="id">Идентификатор удаляемой сущности.</param>
    /// <param name="cancellationToken">Токен отмены операции.</param>
    /// <returns>true, если запись удалена; false, если запись отсутствует.</returns>
    public Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default);
}
