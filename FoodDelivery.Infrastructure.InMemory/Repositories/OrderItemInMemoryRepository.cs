using FoodDelivery.Domain.Data;
using FoodDelivery.Domain.Interfaces;
using FoodDelivery.Domain.Model;

namespace FoodDelivery.Infrastructure.InMemory.Repositories;

/// <summary>
/// Репозиторий позиций заказов в оперативной памяти
/// </summary>
public class OrderItemInMemoryRepository : IRepository<OrderItem, int>
{
    private readonly List<OrderItem> _orderItems = [.. FoodDeliveryData.OrderItems];

    /// <summary>
    /// Создание новой записи
    /// </summary>
    public Task<OrderItem> Create(OrderItem entity)
    {
        entity.Id = _orderItems.Count > 0 ? _orderItems.Max(i => i.Id) + 1 : 1;
        _orderItems.Add(entity);
        return Task.FromResult(entity);
    }

    /// <summary>
    /// Получение записи по идентификатору
    /// </summary>
    public Task<OrderItem?> Read(int entityId)
    {
        return Task.FromResult(_orderItems.FirstOrDefault(i => i.Id == entityId));
    }

    /// <summary>
    /// Получение списка всех записей
    /// </summary>
    public Task<IList<OrderItem>> ReadAll()
    {
        return Task.FromResult<IList<OrderItem>>([.. _orderItems]);
    }

    /// <summary>
    /// Обновление существующей записи
    /// </summary>
    public Task<OrderItem> Update(OrderItem entity)
    {
        var existing = _orderItems.FirstOrDefault(i => i.Id == entity.Id)
            ?? throw new KeyNotFoundException($"Позиция заказа с идентификатором {entity.Id} не найдена");

        existing.OrderId = entity.OrderId;
        existing.DishId = entity.DishId;
        existing.Quantity = entity.Quantity;
        existing.UnitPrice = entity.UnitPrice;
        return Task.FromResult(existing);
    }

    /// <summary>
    /// Удаление записи по идентификатору
    /// </summary>
    public Task<bool> Delete(int entityId)
    {
        var existing = _orderItems.FirstOrDefault(i => i.Id == entityId);
        return Task.FromResult(existing is not null && _orderItems.Remove(existing));
    }
}
