using DryCleaning.Domain.Data;
using DryCleaning.Domain.Models;

namespace DryCleaning.Infrastructure.Repositories;

/// <summary>
/// Реализация репозитория заказов с хранением данных в памяти
/// </summary>
public class InMemoryOrderRepository : IOrderRepository
{
    private readonly List<Order> _orders = DataSeed.GetOrders();

    /// <inheritdoc />
    public Task<IEnumerable<Order>> GetAllAsync(CancellationToken ct = default)
        => Task.FromResult<IEnumerable<Order>>(_orders);

    /// <inheritdoc />
    public Task<Order?> GetByIdAsync(int id, CancellationToken ct = default)
        => Task.FromResult(_orders.FirstOrDefault(o => o.Id == id));

    /// <inheritdoc />
    public Task AddAsync(Order entity, CancellationToken ct = default)
    {
        entity.Id = _orders.Any() ? _orders.Max(o => o.Id) + 1 : 1;
        _orders.Add(entity);
        return Task.CompletedTask;
    }

    /// <inheritdoc />
    public Task UpdateAsync(Order entity, CancellationToken ct = default)
    {
        var index = _orders.FindIndex(o => o.Id == entity.Id);
        if (index != -1) _orders[index] = entity;
        return Task.CompletedTask;
    }

    /// <inheritdoc />
    public Task DeleteAsync(int id, CancellationToken ct = default)
    {
        var entity = _orders.FirstOrDefault(o => o.Id == id);
        if (entity != null) _orders.Remove(entity);
        return Task.CompletedTask;
    }
}
