using FoodDelivery.Application.Contracts.Dto;
using FoodDelivery.Application.Contracts.Interfaces;
using FoodDelivery.Application.Mapping;
using FoodDelivery.Domain.Interfaces;
using FoodDelivery.Domain.Model;
using FoodDelivery.Domain.Services;

namespace FoodDelivery.Application.Services;

/// <summary>
/// Служба для CRUD-операций над позициями заказов
/// </summary>
public class OrderItemService(
    IRepository<OrderItem, int> orderItemRepository,
    IRepository<Order, int> orderRepository,
    IRepository<Dish, int> dishRepository) : IApplicationService<OrderItemDto, OrderItemCreateUpdateDto, int>
{
    /// <summary>
    /// Создание новой записи
    /// </summary>
    public async Task<OrderItemDto> Create(OrderItemCreateUpdateDto dto)
    {
        if (dto.Quantity <= 0)
        {
            throw new ArgumentException("Количество единиц блюда должно быть положительным");
        }

        var order = await orderRepository.Read(dto.OrderId)
            ?? throw new KeyNotFoundException($"Заказ с идентификатором {dto.OrderId} не найден");

        var dish = await dishRepository.Read(dto.DishId)
            ?? throw new KeyNotFoundException($"Блюдо с идентификатором {dto.DishId} не найдено");

        var orderItem = new OrderItem
        {
            OrderId = order.Id,
            DishId = dish.Id,
            Quantity = dto.Quantity,
            UnitPrice = dish.Price
        };

        var created = await orderItemRepository.Create(orderItem);
        await RecalculateOrderTotal(order.Id);

        return created.ToDto();
    }

    /// <summary>
    /// Получение записи по идентификатору
    /// </summary>
    public async Task<OrderItemDto?> Get(int dtoId)
    {
        var item = await orderItemRepository.Read(dtoId);
        return item?.ToDto();
    }

    /// <summary>
    /// Получение списка всех записей
    /// </summary>
    public async Task<IList<OrderItemDto>> GetAll()
    {
        var items = await orderItemRepository.ReadAll();
        return [.. items.Select(item => item.ToDto())];
    }

    /// <summary>
    /// Обновление существующей записи
    /// </summary>
    public async Task<OrderItemDto> Update(OrderItemCreateUpdateDto dto, int dtoId)
    {
        if (dto.Quantity <= 0)
        {
            throw new ArgumentException("Количество единиц блюда должно быть положительным");
        }

        var existing = await orderItemRepository.Read(dtoId)
            ?? throw new KeyNotFoundException($"Позиция заказа с идентификатором {dtoId} не найдена");

        var previousOrderId = existing.OrderId;

        var order = await orderRepository.Read(dto.OrderId)
            ?? throw new KeyNotFoundException($"Заказ с идентификатором {dto.OrderId} не найден");

        var dish = await dishRepository.Read(dto.DishId)
            ?? throw new KeyNotFoundException($"Блюдо с идентификатором {dto.DishId} не найдено");

        existing.OrderId = order.Id;
        existing.DishId = dish.Id;
        existing.Quantity = dto.Quantity;
        existing.UnitPrice = dish.Price;

        var updated = await orderItemRepository.Update(existing);

        await RecalculateOrderTotal(order.Id);
        if (previousOrderId != order.Id)
        {
            await RecalculateOrderTotal(previousOrderId);
        }

        return updated.ToDto();
    }

    /// <summary>
    /// Удаление записи по идентификатору
    /// </summary>
    public async Task<bool> Delete(int dtoId)
    {
        var existing = await orderItemRepository.Read(dtoId);
        if (existing is null)
        {
            return false;
        }

        var orderId = existing.OrderId;
        var deleted = await orderItemRepository.Delete(dtoId);
        if (deleted)
        {
            await RecalculateOrderTotal(orderId);
        }

        return deleted;
    }

    private async Task RecalculateOrderTotal(int orderId)
    {
        var order = await orderRepository.Read(orderId);
        if (order is null)
        {
            return;
        }

        var allItems = await orderItemRepository.ReadAll();
        var orderItems = allItems.Where(item => item.OrderId == orderId).ToList();
        order.Items = orderItems;
        order.Total = OrderCostCalculator.CalculateTotal(orderItems, order.DeliveryFee);
        await orderRepository.Update(order);
    }
}
