using System.Linq.Expressions;

namespace FoodDelivery.Application;

/// <summary>
/// Асинхронный доступ к сущностям.
/// </summary>
/// <typeparam name="T">Тип сущности.</typeparam>
public interface IRepository<T> where T : class
{
    /// <summary>
    /// Получает все сущности.
    /// </summary>
    /// <param name="cancellationToken">Токен отмены операции.</param>
    Task<IReadOnlyList<T>> GetAllAsync(CancellationToken cancellationToken);

    /// <summary>
    /// Находит сущность по идентификатору.
    /// </summary>
    /// <param name="id">Идентификатор искомой сущности.</param>
    /// <param name="cancellationToken">Токен отмены операции.</param>
    Task<T?> GetByIdAsync(int id, CancellationToken cancellationToken);

    /// <summary>
    /// Проверяет наличие сущности, которая соответствует условию <paramref name="predicate"/>.
    /// </summary>
    /// <param name="predicate">Условие поиска.</param>
    /// <param name="cancellationToken">Токен отмены операции.</param>
    Task<bool> AnyAsync(Expression<Func<T, bool>> predicate, CancellationToken cancellationToken);

    /// <summary>
    /// Добавляет сущность.
    /// </summary>
    /// <param name="entity">Добавляемая сущность.</param>
    /// <param name="cancellationToken">Токен отмены операции.</param>
    Task<T> AddAsync(T entity, CancellationToken cancellationToken);

    /// <summary>
    /// Заменяет сущность.
    /// </summary>
    /// <param name="id">Идентификатор заменяемой сущности.</param>
    /// <param name="entity">Новые данные сущности.</param>
    /// <param name="cancellationToken">Токен отмены операции.</param>
    Task<bool> UpdateAsync(int id, T entity, CancellationToken cancellationToken);

    /// <summary>
    /// Удаляет сущность.
    /// </summary>
    /// <param name="id">Идентификатор удаляемой сущности.</param>
    /// <param name="cancellationToken">Токен отмены операции.</param>
    Task<bool> DeleteAsync(int id, CancellationToken cancellationToken);
}
