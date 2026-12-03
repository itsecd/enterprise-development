using FoodDelivery.Application.Abstractions;
using FoodDelivery.Domain;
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
        : base(seedData.Orders, order => order.Id)
    {
        _lastOrderItemId = seedData.Orders
            .SelectMany(order => order.Items)
            .Select(item => item.Id)
            .DefaultIfEmpty(0)
            .Max();
    }

    /// <inheritdoc />
    public int GenerateNextOrderItemId()
    {
        return Interlocked.Increment(ref _lastOrderItemId);
    }
}
