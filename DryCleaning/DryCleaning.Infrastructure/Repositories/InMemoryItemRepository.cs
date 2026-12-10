using DryCleaning.Domain.Data;
using DryCleaning.Domain.Models;

namespace DryCleaning.Infrastructure.Repositories;

/// <summary>
/// Реализация репозитория изделий с хранением данных в памяти
/// </summary>
public class InMemoryItemRepository : IItemRepository
{
    private readonly List<Item> _items = DataSeed.GetItems();

    /// <inheritdoc />
    public Task<IEnumerable<Item>> GetAllAsync(CancellationToken ct = default)
        => Task.FromResult<IEnumerable<Item>>(_items);

    /// <inheritdoc />
    public Task<Item?> GetByIdAsync(int id, CancellationToken ct = default)
        => Task.FromResult(_items.FirstOrDefault(i => i.Id == id));

    /// <inheritdoc />
    public Task AddAsync(Item entity, CancellationToken ct = default)
    {
        entity.Id = _items.Count > 0 ? _items.Max(i => i.Id) + 1 : 1;
        _items.Add(entity);
        return Task.CompletedTask;
    }

    /// <inheritdoc />
    public Task UpdateAsync(Item entity, CancellationToken ct = default)
    {
        var index = _items.FindIndex(i => i.Id == entity.Id);
        if (index != -1) _items[index] = entity;
        return Task.CompletedTask;
    }

    /// <inheritdoc />
    public Task DeleteAsync(int id, CancellationToken ct = default)
    {
        var entity = _items.FirstOrDefault(i => i.Id == id);
        if (entity != null) _items.Remove(entity);
        return Task.CompletedTask;
    }
}
