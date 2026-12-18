using System.Linq.Expressions;
using FitnessClub.Domain.Interfaces;

namespace FitnessClub.Infrastructure.InMemory.Repositories;

/// <summary>
/// Базовый репозиторий для хранения сущностей в памяти.
/// </summary>
/// <typeparam name="T">Тип сущности репозитория.</typeparam>
/// <param name="items">Рабочая коллекция сущностей.</param>
/// <param name="syncRoot">Объект синхронизации рабочих коллекций.</param>
/// <param name="getId">Функция получения идентификатора сущности.</param>
/// <param name="setId">Действие для установки идентификатора сущности.</param>
public abstract class InMemoryRepository<T>(
    List<T> items,
    object syncRoot,
    Func<T, int> getId,
    Action<T, int> setId) : IRepository<T>
    where T : class
{
    /// <summary>
    /// Рабочая коллекция сущностей репозитория.
    /// </summary>
    protected readonly List<T> Items = items;
    /// <summary>
    /// Объект синхронизации доступа к коллекциям.
    /// </summary>
    protected readonly object SyncRoot = syncRoot;

    private readonly Func<T, int> _getId = getId;
    private readonly Action<T, int> _setId = setId;
    private int _nextId = items.Count == 0
        ? 1
        : items.Max(getId) + 1;

    /// <inheritdoc />
    public virtual Task<IReadOnlyList<TResult>> QueryAsync<TResult>(
        Func<IQueryable<T>, IQueryable<TResult>> query,
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        lock (SyncRoot)
        {
            return Task.FromResult<IReadOnlyList<TResult>>(query(Items.AsQueryable()).ToList());
        }
    }

    /// <inheritdoc />
    public Task<bool> AnyAsync(Expression<Func<T, bool>> predicate, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        lock (SyncRoot)
        {
            return Task.FromResult(Items.AsQueryable().Any(predicate));
        }
    }

    /// <inheritdoc />
    public Task<T?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        lock (SyncRoot)
        {
            return Task.FromResult(Items.FirstOrDefault(item => _getId(item) == id));
        }
    }

    /// <inheritdoc />
    public Task<TResult?> GetByIdAsync<TResult>(
        int id,
        Expression<Func<T, TResult>> selector,
        CancellationToken cancellationToken = default) where TResult : class
    {
        cancellationToken.ThrowIfCancellationRequested();
        lock (SyncRoot)
        {
            var result = Items.AsQueryable()
                .Where(item => _getId(item) == id)
                .Select(selector)
                .SingleOrDefault();

            return Task.FromResult(result);
        }
    }

    /// <inheritdoc />
    public Task<T> AddAsync(T entity, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        lock (SyncRoot)
        {
            _setId(entity, _nextId++);
            Items.Add(entity);

            return Task.FromResult(entity);
        }
    }

    /// <inheritdoc />
    public abstract Task<bool> UpdateAsync(int id, T entity, CancellationToken cancellationToken = default);

    /// <inheritdoc />
    public virtual Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        lock (SyncRoot)
        {
            var entity = Items.FirstOrDefault(item => _getId(item) == id);
            return Task.FromResult(entity is not null && Items.Remove(entity));
        }
    }
}
