using TransportCompany.Domain;
using TransportCompany.Domain.Repositories;
using TransportCompany.Infrastructure.Storage;

namespace TransportCompany.Infrastructure.Repositories;

/// <summary>
/// Реализация репозитория для хранения сущностей в оперативной памяти
/// </summary>
public class InMemoryRepository<TEntity> : IRepository<TEntity>
    where TEntity : class, IEntity
{
    private readonly List<TEntity> _items;
    private int _nextId;

    /// <summary>
    /// Инициализирует репозиторий на основе общего хранилища в памяти
    /// </summary>
    public InMemoryRepository(InMemoryStorage storage)
    {
        _items = storage.Set<TEntity>();
        _nextId = _items.Count > 0 ? _items.Max(item => item.Id) + 1 : 1;
    }

    /// <inheritdoc />
    public IReadOnlyList<TEntity> GetAll() => _items.AsReadOnly();

    /// <inheritdoc />
    public TEntity? GetById(int id) => _items.FirstOrDefault(item => item.Id == id);

    /// <inheritdoc />
    public TEntity Add(TEntity entity)
    {
        entity.Id = _nextId++;
        _items.Add(entity);
        return entity;
    }

    /// <inheritdoc />
    public bool Update(int id, TEntity entity)
    {
        var index = _items.FindIndex(item => item.Id == id);
        if (index == -1)
            return false;

        entity.Id = id;
        _items[index] = entity;
        return true;
    }

    /// <inheritdoc />
    public bool Delete(int id)
    {
        var index = _items.FindIndex(item => item.Id == id);
        if (index == -1)
            return false;

        _items.RemoveAt(index);
        return true;
    }
}