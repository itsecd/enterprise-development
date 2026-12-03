using FoodDelivery.Application.Contracts.Dto;
using FoodDelivery.Application.Contracts.Interfaces;
using FoodDelivery.Application.Mapping;
using FoodDelivery.Domain.Interfaces;
using FoodDelivery.Domain.Model;
using FoodDelivery.Domain.Services;

namespace FoodDelivery.Application.Services;

/// <summary>
/// Служба для CRUD-операций над заказами
/// </summary>
public class OrderService(
    IRepository<Order, int> orderRepository,
    IRepository<OrderItem, int> orderItemRepository,
    IRepository<Customer, int> customerRepository,
    IRepository<Restaurant, int> restaurantRepository,
    IRepository<Courier, int> courierRepository) : IOrderService
{
    /// <summary>
    /// Создание новой записи
    /// </summary>
    public async Task<OrderDto> Create(OrderCreateUpdateDto dto)
    {
        var customer = await customerRepository.Read(dto.CustomerId)
            ?? throw new KeyNotFoundException($"Клиент с идентификатором {dto.CustomerId} не найден");

        var restaurant = await restaurantRepository.Read(dto.RestaurantId)
            ?? throw new KeyNotFoundException($"Ресторан с идентификатором {dto.RestaurantId} не найден");

        if (dto.CourierId.HasValue)
        {
            _ = await courierRepository.Read(dto.CourierId.Value)
                ?? throw new KeyNotFoundException($"Курьер с идентификатором {dto.CourierId.Value} не найден");
        }

        var order = new Order
        {
            CustomerId = customer.Id,
            RestaurantId = restaurant.Id,
            CourierId = dto.CourierId,
            CreatedAt = dto.CreatedAt,
            DeliveredAt = dto.DeliveredAt,
            DeliveryAddress = dto.DeliveryAddress,
            Status = dto.Status,
            PaymentMethod = dto.PaymentMethod,
            DeliveryFee = dto.DeliveryFee
        };

        order.Total = OrderCostCalculator.CalculateTotal(order);

        var created = await orderRepository.Create(order);
        return created.ToDto();
    }

    /// <summary>
    /// Получение записи по идентификатору
    /// </summary>
    public async Task<OrderDto?> Get(int dtoId)
    {
        var order = await orderRepository.Read(dtoId);
        return order?.ToDto();
    }

    /// <summary>
    /// Получение списка всех записей
    /// </summary>
    public async Task<IList<OrderDto>> GetAll()
    {
        var orders = await orderRepository.ReadAll();
        return [.. orders.Select(order => order.ToDto())];
    }

    /// <summary>
    /// Обновление существующей записи
    /// </summary>
    public async Task<OrderDto> Update(OrderCreateUpdateDto dto, int dtoId)
    {
        var existing = await orderRepository.Read(dtoId)
            ?? throw new KeyNotFoundException($"Заказ с идентификатором {dtoId} не найден");

        var customer = await customerRepository.Read(dto.CustomerId)
            ?? throw new KeyNotFoundException($"Клиент с идентификатором {dto.CustomerId} не найден");

        var restaurant = await restaurantRepository.Read(dto.RestaurantId)
            ?? throw new KeyNotFoundException($"Ресторан с идентификатором {dto.RestaurantId} не найден");

        if (dto.CourierId.HasValue)
        {
            _ = await courierRepository.Read(dto.CourierId.Value)
                ?? throw new KeyNotFoundException($"Курьер с идентификатором {dto.CourierId.Value} не найден");
        }

        existing.CustomerId = customer.Id;
        existing.RestaurantId = restaurant.Id;
        existing.CourierId = dto.CourierId;
        existing.CreatedAt = dto.CreatedAt;
        existing.DeliveredAt = dto.DeliveredAt;
        existing.DeliveryAddress = dto.DeliveryAddress;
        existing.Status = dto.Status;
        existing.PaymentMethod = dto.PaymentMethod;
        existing.DeliveryFee = dto.DeliveryFee;
        existing.Total = OrderCostCalculator.CalculateTotal(existing);

        var updated = await orderRepository.Update(existing);
        return updated.ToDto();
    }

    /// <summary>
    /// Удаление записи по идентификатору
    /// </summary>
    public async Task<bool> Delete(int dtoId)
    {
        return await orderRepository.Delete(dtoId);
    }

    /// <summary>
    /// Получение списка позиций заказа
    /// </summary>
    public async Task<IList<OrderItemDto>> GetOrderItems(int orderId)
    {
        var items = await orderItemRepository.ReadAll();
        return [.. items.Where(item => item.OrderId == orderId).Select(item => item.ToDto())];
    }
}
