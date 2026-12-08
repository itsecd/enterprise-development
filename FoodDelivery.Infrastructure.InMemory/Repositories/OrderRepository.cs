using FoodDelivery.Domain;
using FoodDelivery.Domain.Repositories;
using FoodDelivery.Infrastructure.InMemory.Data;

namespace FoodDelivery.Infrastructure.InMemory.Repositories;

/// <summary>
/// Потокобезопасный in-memory репозиторий заказов.
/// </summary>
public class OrderRepository : InMemoryRepositoryBase<Order>, IOrderRepository
{
    private int _lastOrderItemId;

    /// <summary>
    /// Инициализирует репозиторий заказов начальными данными.
    /// </summary>
    /// <param name="seedData">Набор начальных данных.</param>
    public OrderRepository(FoodDeliverySeedData seedData)
        : base(seedData.Orders, order => order.Id, (order, id) => order.Id = id)
    {
        _lastOrderItemId = seedData.Orders
            .SelectMany(order => order.Items)
            .Select(item => item.Id)
            .DefaultIfEmpty(0)
            .Max();
    }

    /// <inheritdoc />
    public override async Task<Order> AddAsync(Order entity)
    {
        var added = await base.AddAsync(entity);
        AssignOrderItemIds(added);
        return added;
    }

    /// <inheritdoc />
    public override async Task<Order> UpdateAsync(int id, Order entity)
    {
        var updated = await base.UpdateAsync(id, entity);
        AssignOrderItemIds(updated);
        return updated;
    }

    private void AssignOrderItemIds(Order order)
    {
        foreach (var item in order.Items)
        {
            item.OrderId = order.Id;
            if (item.Id <= 0)
            {
                item.Id = Interlocked.Increment(ref _lastOrderItemId);
            }
        }
    }
}
