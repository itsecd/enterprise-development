using FoodDelivery.Application;
using FoodDelivery.Domain;
using FoodDelivery.Domain.Entities;

namespace FoodDelivery.Infrastructure;

/// <summary>
/// Хранит данные позиций заказов в памяти.
/// </summary>
/// <param name="seed">Начальные данные позиций заказов.</param>
public class OrderItemRepository(DataSeeder seed) : IRepository<OrderItem>
{
    private readonly List<OrderItem> _items = seed.OrderItems.ToList();

    /// <inheritdoc />
    public IReadOnlyList<OrderItem> GetAll() => _items.ToArray();

    /// <inheritdoc />
    public OrderItem? GetById(int id) => _items.Find(item => item.Id == id);

    /// <inheritdoc />
    public OrderItem Add(OrderItem entity)
    {
        var id = _items.Count == 0 ? 1 : _items.Max(item => item.Id) + 1;
        entity.Id = id;
        _items.Add(entity);
        return entity;
    }

    /// <inheritdoc />
    public bool Update(int id, OrderItem entity)
    {
        var index = _items.FindIndex(item => item.Id == id);
        if (index < 0)
        {
            return false;
        }

        entity.Id = id;
        _items[index] = entity;
        return true;
    }

    /// <inheritdoc />
    public bool Delete(int id)
    {
        var index = _items.FindIndex(item => item.Id == id);
        if (index < 0)
        {
            return false;
        }

        _items.RemoveAt(index);
        return true;
    }
}
