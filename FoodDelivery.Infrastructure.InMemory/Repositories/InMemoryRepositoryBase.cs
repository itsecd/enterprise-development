using FoodDelivery.Domain.Repositories;

namespace FoodDelivery.Infrastructure.InMemory.Repositories;

/// <summary>
/// Потокобезопасная асинхронная базовая реализация in-memory репозитория для сущностей с целочисленным идентификатором.
/// </summary>
/// <typeparam name="TEntity">Тип доменной сущности.</typeparam>
public abstract class InMemoryRepositoryBase<TEntity> : IRepository<TEntity, int>
    where TEntity : class
{
    private readonly Lock _syncRoot = new();
    private readonly Dictionary<int, TEntity> _storage;
    private readonly Func<TEntity, int> _idSelector;
    private readonly Action<TEntity, int> _idSetter;
    private int _lastId;

    /// <summary>
    /// Инициализирует репозиторий начальным набором сущностей.
    /// </summary>
    /// <param name="seedEntities">Начальные данные для заполнения хранилища.</param>
    /// <param name="idSelector">Функция извлечения идентификатора из сущности.</param>
    /// <param name="idSetter">Действие установки идентификатора сущности.</param>
    protected InMemoryRepositoryBase(
        IEnumerable<TEntity> seedEntities,
        Func<TEntity, int> idSelector,
        Action<TEntity, int> idSetter)
    {
        _idSelector = idSelector;
        _idSetter = idSetter;
        _storage = [];

        foreach (var entity in seedEntities)
        {
            var id = _idSelector(entity);
            _storage[id] = entity;

            if (id > _lastId)
            {
                _lastId = id;
            }
        }
    }

    /// <inheritdoc />
    public virtual Task<IReadOnlyList<TEntity>> GetAllAsync()
    {
        lock (_syncRoot)
        {
            IReadOnlyList<TEntity> result = [.. _storage.Values.OrderBy(_idSelector)];
            return Task.FromResult(result);
        }
    }

    /// <inheritdoc />
    public virtual Task<TEntity?> GetByIdAsync(int id)
    {
        lock (_syncRoot)
        {
            return Task.FromResult(_storage.GetValueOrDefault(id));
        }
    }

    /// <inheritdoc />
    public virtual Task<TEntity> AddAsync(TEntity entity)
    {
        lock (_syncRoot)
        {
            var id = _idSelector(entity);
            if (id <= 0)
            {
                id = Interlocked.Increment(ref _lastId);
                _idSetter(entity, id);
            }
            else if (id > _lastId)
            {
                _lastId = id;
            }

            _storage[id] = entity;
            return Task.FromResult(entity);
        }
    }

    /// <inheritdoc />
    public virtual Task<TEntity> UpdateAsync(int id, TEntity entity)
    {
        lock (_syncRoot)
        {
            if (!_storage.ContainsKey(id))
            {
                throw new KeyNotFoundException($"Сущность типа {typeof(TEntity).Name} с идентификатором {id} не найдена.");
            }

            _idSetter(entity, id);
            _storage[id] = entity;
            return Task.FromResult(entity);
        }
    }

    /// <inheritdoc />
    public virtual Task<bool> DeleteAsync(int id)
    {
        lock (_syncRoot)
        {
            return Task.FromResult(_storage.Remove(id));
        }
    }
}
