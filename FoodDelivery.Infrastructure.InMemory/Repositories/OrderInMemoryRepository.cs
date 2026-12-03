using FoodDelivery.Domain.Data;
using FoodDelivery.Domain.Interfaces;
using FoodDelivery.Domain.Model;

namespace FoodDelivery.Infrastructure.InMemory.Repositories;

/// <summary>
/// Репозиторий заказов в оперативной памяти
/// </summary>
public class OrderInMemoryRepository : IRepository<Order, int>
{
    private readonly List<Order> _orders = [.. FoodDeliveryData.Orders];

    /// <summary>
    /// Создание новой записи
    /// </summary>
    public Task<Order> Create(Order entity)
    {
        entity.Id = _orders.Count > 0 ? _orders.Max(o => o.Id) + 1 : 1;
        _orders.Add(entity);
        return Task.FromResult(entity);
    }

    /// <summary>
    /// Получение записи по идентификатору
    /// </summary>
    public Task<Order?> Read(int entityId)
    {
        return Task.FromResult(_orders.FirstOrDefault(o => o.Id == entityId));
    }

    /// <summary>
    /// Получение списка всех записей
    /// </summary>
    public Task<IList<Order>> ReadAll()
    {
        return Task.FromResult<IList<Order>>([.. _orders]);
    }

    /// <summary>
    /// Обновление существующей записи
    /// </summary>
    public Task<Order> Update(Order entity)
    {
        var existing = _orders.FirstOrDefault(o => o.Id == entity.Id)
            ?? throw new KeyNotFoundException($"Заказ с идентификатором {entity.Id} не найден");

        existing.CustomerId = entity.CustomerId;
        existing.RestaurantId = entity.RestaurantId;
        existing.CourierId = entity.CourierId;
        existing.CreatedAt = entity.CreatedAt;
        existing.DeliveredAt = entity.DeliveredAt;
        existing.DeliveryAddress = entity.DeliveryAddress;
        existing.Status = entity.Status;
        existing.PaymentMethod = entity.PaymentMethod;
        existing.DeliveryFee = entity.DeliveryFee;
        existing.Total = entity.Total;
        existing.Items = entity.Items;
        return Task.FromResult(existing);
    }

    /// <summary>
    /// Удаление записи по идентификатору
    /// </summary>
    public Task<bool> Delete(int entityId)
    {
        var existing = _orders.FirstOrDefault(o => o.Id == entityId);
        return Task.FromResult(existing is not null && _orders.Remove(existing));
    }
}
