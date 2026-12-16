using FoodDelivery.Domain.Data;
using FoodDelivery.Domain.Interfaces;
using FoodDelivery.Domain.Model;

namespace FoodDelivery.Infrastructure.InMemory.Repositories;

/// <summary>
/// Репозиторий заказов в оперативной памяти
/// </summary>
public class OrderInMemoryRepository(IRepository<OrderItem, int>? orderItemRepository = null) : IOrderRepository
{
    private readonly List<Order> _orders = [.. FoodDeliveryData.Orders];

    /// <summary>
    /// Создание новой записи
    /// </summary>
    public async Task<Order> Create(Order entity)
    {
        entity.Id = _orders.Count > 0 ? _orders.Max(o => o.Id) + 1 : 1;
        foreach (var item in entity.Items)
        {
            item.OrderId = entity.Id;
            if (orderItemRepository is not null)
            {
                await orderItemRepository.Create(item);
            }
        }

        _orders.Add(entity);
        return entity;
    }

    /// <summary>
    /// Пакетное создание списка заказов
    /// </summary>
    public async Task<IList<Order>> CreateRange(IList<Order> entities)
    {
        var nextId = _orders.Count > 0 ? _orders.Max(o => o.Id) + 1 : 1;
        foreach (var entity in entities)
        {
            entity.Id = nextId++;
            foreach (var item in entity.Items)
            {
                item.OrderId = entity.Id;
                if (orderItemRepository is not null)
                {
                    await orderItemRepository.Create(item);
                }
            }

            _orders.Add(entity);
        }

        return entities;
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
