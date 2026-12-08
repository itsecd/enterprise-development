using DryCleaning.Domain.Data;
using DryCleaning.Domain.Models;

namespace DryCleaning.Infrastructure.Repositories;

/// <summary>
/// Реализация репозитория изделий с хранением данных в памяти
/// </summary>
public class InMemoryItemRepository : IItemRepository
{
    private readonly List<Item> _items = DataSeed.GetItems();

    public IEnumerable<Item> GetAll() => _items;

    public Item? GetById(int id) => _items.FirstOrDefault(i => i.Id == id);

    public void Add(Item entity)
    {
        entity.Id = _items.Any() ? _items.Max(i => i.Id) + 1 : 1;
        _items.Add(entity);
    }

    public void Update(Item entity)
    {
        var index = _items.FindIndex(i => i.Id == entity.Id);
        if (index != -1) _items[index] = entity;
    }

    public void Delete(int id)
    {
        var entity = GetById(id);
        if (entity != null) _items.Remove(entity);
    }
}

