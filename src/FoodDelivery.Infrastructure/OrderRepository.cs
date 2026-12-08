using FoodDelivery.Application;
using FoodDelivery.Domain;
using FoodDelivery.Domain.Entities;

namespace FoodDelivery.Infrastructure;

/// <summary>
/// Хранит данные заказов в памяти.
/// </summary>
/// <param name="seed">Начальные данные заказов.</param>
public class OrderRepository(DataSeeder seed) : IRepository<Order>
{
    private readonly List<Order> _items = seed.Orders.ToList();

    /// <inheritdoc />
    public IReadOnlyList<Order> GetAll() => _items.ToArray();

    /// <inheritdoc />
    public Order? GetById(int id) => _items.Find(item => item.Id == id);

    /// <inheritdoc />
    public Order Add(Order entity)
    {
        var id = _items.Count == 0 ? 1 : _items.Max(item => item.Id) + 1;
        entity.Id = id;
        _items.Add(entity);
        return entity;
    }

    /// <inheritdoc />
    public bool Update(int id, Order entity)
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
