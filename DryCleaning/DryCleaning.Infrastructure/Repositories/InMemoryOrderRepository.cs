using DryCleaning.Domain.Data;
using DryCleaning.Domain.Models;

namespace DryCleaning.Infrastructure.Repositories;

/// <summary>
/// Реализация репозитория заказов с хранением данных в памяти
/// </summary>
public class InMemoryOrderRepository : IOrderRepository
{
    private readonly List<Order> _orders = DataSeed.GetOrders();

    public IEnumerable<Order> GetAll() => _orders;

    public Order? GetById(int id) => _orders.FirstOrDefault(o => o.Id == id);

    public void Add(Order entity)
    {
        entity.Id = _orders.Any() ? _orders.Max(o => o.Id) + 1 : 1;
        _orders.Add(entity);
    }

    public void Update(Order entity)
    {
        var index = _orders.FindIndex(o => o.Id == entity.Id);
        if (index != -1) _orders[index] = entity;
    }

    public void Delete(int id)
    {
        var entity = GetById(id);
        if (entity != null) _orders.Remove(entity);
    }
}

