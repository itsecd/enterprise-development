using FoodDelivery.Application.Abstractions;

namespace FoodDelivery.Infrastructure.InMemory.Repositories;

/// <summary>
/// Потокобезопасная базовая реализация in-memory репозитория для сущностей с целочисленным идентификатором.
/// </summary>
/// <typeparam name="TEntity">Тип доменной сущности.</typeparam>
public abstract class InMemoryRepositoryBase<TEntity> : IRepository<TEntity, int>
    where TEntity : class
{
    private readonly Lock _syncRoot = new();
    private readonly Dictionary<int, TEntity> _storage;
    private readonly Func<TEntity, int> _idSelector;
    private int _lastId;

    /// <summary>
    /// Инициализирует репозиторий начальным набором сущностей.
    /// </summary>
    /// <param name="seedEntities">Начальные данные для заполнения хранилища.</param>
    /// <param name="idSelector">Функция извлечения идентификатора из сущности.</param>
    protected InMemoryRepositoryBase(IEnumerable<TEntity> seedEntities, Func<TEntity, int> idSelector)
    {
        _idSelector = idSelector;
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
    public IReadOnlyList<TEntity> GetAll()
    {
        lock (_syncRoot)
        {
            return [.. _storage.Values.OrderBy(_idSelector)];
        }
    }

    /// <inheritdoc />
    public TEntity? GetById(int id)
    {
        lock (_syncRoot)
        {
            return _storage.GetValueOrDefault(id);
        }
    }

    /// <inheritdoc />
    public TEntity Add(TEntity entity)
    {
        lock (_syncRoot)
        {
            var id = _idSelector(entity);
            _storage[id] = entity;

            if (id > _lastId)
            {
                _lastId = id;
            }

            return entity;
        }
    }

    /// <inheritdoc />
    public TEntity? Update(int id, TEntity entity)
    {
        lock (_syncRoot)
        {
            if (!_storage.ContainsKey(id))
            {
                return null;
            }

            _storage[id] = entity;
            return entity;
        }
    }

    /// <inheritdoc />
    public bool Delete(int id)
    {
        lock (_syncRoot)
        {
            return _storage.Remove(id);
        }
    }

    /// <inheritdoc />
    public int GenerateNextId()
    {
        return Interlocked.Increment(ref _lastId);
    }
}
