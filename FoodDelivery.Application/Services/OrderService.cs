using System.ComponentModel.DataAnnotations;
using FoodDelivery.Application.Contracts.DTOs;
using FoodDelivery.Application.Contracts.Interfaces;
using FoodDelivery.Domain.Entities;
using FoodDelivery.Domain.Repositories;


namespace FoodDelivery.Application.Services;

/// <summary>
/// Реализует прикладные операции над заказами
/// </summary>
public class OrderService(
    IOrderRepository orderRepository,
    IRepository<Customer> customerRepository,
    IRepository<Restaurant> restaurantRepository,
    IRepository<Dish> dishRepository)
    : IOrderService
{
    /// <inheritdoc />
    public Task<OrderDto> CreateAsync(OrderCreateUpdateDto dto)
    {
        return CreateOrderAsync(dto, [], CancellationToken.None);
    }

    /// <inheritdoc />
    public async Task<OrderDto> CreateGeneratedAsync(
        GeneratedOrderDto dto,
        CancellationToken cancellationToken)
    {
        if (dto.CustomerId <= 0 || dto.RestaurantId <= 0)
        {
            throw new ValidationException(
                "Идентификаторы клиента и ресторана должны быть положительными");
        }

        if (dto.CreatedAt < new DateTime(2000, 1, 1)
            || dto.CreatedAt.Kind != DateTimeKind.Unspecified
            || (dto.DeliveredAt is { } deliveredAt
                && (deliveredAt <= dto.CreatedAt || deliveredAt.Kind != DateTimeKind.Unspecified)))
        {
            throw new ValidationException(
                "Некорректные дата создания или дата доставки заказа");
        }

        if (dto.Items is null || dto.Items.Count == 0)
        {
            throw new ValidationException("Заказ должен содержать хотя бы одну позицию");
        }

        var items = new List<OrderItem>(dto.Items.Count);

        foreach (var item in dto.Items)
        {
            cancellationToken.ThrowIfCancellationRequested();

            if (item is null || item.DishId <= 0 || item.Quantity is < 1 or > 100)
            {
                throw new ValidationException(
                    "Позиция заказа содержит некорректное блюдо или количество");
            }

            var dish = await dishRepository.GetByIdAsync(item.DishId);

            if (dish is null || dish.RestaurantId != dto.RestaurantId)
            {
                throw new ValidationException(
                    $"Блюдо {item.DishId} отсутствует в меню ресторана {dto.RestaurantId}");
            }

            items.Add(new OrderItem
            {
                Id = 0,
                OrderId = 0,
                DishId = dish.Id,
                Dish = dish,
                Quantity = item.Quantity
            });
        }

        try
        {
            var order = new OrderCreateUpdateDto(
                dto.CustomerId,
                dto.RestaurantId,
                dto.CreatedAt,
                dto.DeliveredAt);

            return await CreateOrderAsync(order, items, cancellationToken);
        }
        catch (KeyNotFoundException exception)
        {
            throw new ValidationException(exception.Message, exception);
        }
    }

    private async Task<OrderDto> CreateOrderAsync(
        OrderCreateUpdateDto dto,
        List<OrderItem> items,
        CancellationToken cancellationToken)
    {
        var customer = await customerRepository.GetByIdAsync(dto.CustomerId)
            ?? throw new KeyNotFoundException(
                $"Покупатель с идентификатором {dto.CustomerId} не найден");

        var restaurant = await restaurantRepository.GetByIdAsync(dto.RestaurantId)
            ?? throw new KeyNotFoundException(
                $"Ресторан с идентификатором {dto.RestaurantId} не найден");

        var order = new Order
        {
            Id = 0,
            CustomerId = customer.Id,
            Customer = customer,
            RestaurantId = restaurant.Id,
            Restaurant = restaurant,
            CreatedAt = dto.CreatedAt,
            DeliveredAt = dto.DeliveredAt,
            Items = items
        };

        cancellationToken.ThrowIfCancellationRequested();

        var createdOrder = await orderRepository.AddAsync(order);

        return MapToDto(createdOrder);
    }

    /// <inheritdoc />
    public async Task<OrderDto?> GetAsync(int id)
    {
        var order = await orderRepository.GetByIdAsync(id);

        return order is null ? null : MapToDto(order);
    }

    /// <inheritdoc />
    public async Task<IList<OrderDto>> GetAllAsync()
    {
        var orders = await orderRepository.GetAllAsync();

        return orders
            .Select(MapToDto)
            .ToList();
    }

    /// <inheritdoc />
    public async Task<OrderDto> UpdateAsync(
        OrderCreateUpdateDto dto,
        int id)
    {
        var order = await orderRepository.GetByIdAsync(id)
            ?? throw new KeyNotFoundException(
                $"Заказ с идентификатором {id} не найден");

        var customer = await customerRepository.GetByIdAsync(dto.CustomerId)
            ?? throw new KeyNotFoundException(
                $"Покупатель с идентификатором {dto.CustomerId} не найден");

        var restaurant = await restaurantRepository.GetByIdAsync(dto.RestaurantId)
            ?? throw new KeyNotFoundException(
                $"Ресторан с идентификатором {dto.RestaurantId} не найден");

        order.CustomerId = customer.Id;
        order.Customer = customer;
        order.RestaurantId = restaurant.Id;
        order.Restaurant = restaurant;
        order.CreatedAt = dto.CreatedAt;
        order.DeliveredAt = dto.DeliveredAt;

        var updatedOrder = await orderRepository.UpdateAsync(order)
            ?? throw new KeyNotFoundException(
                $"Заказ с идентификатором {id} не найден");

        return MapToDto(updatedOrder);
    }

    /// <inheritdoc />
    public async Task<bool> DeleteAsync(int id)
    {
        return await orderRepository.DeleteAsync(id);
    }

    /// <inheritdoc />
    public async Task<IList<OrderDto>> GetNotDeliveredAsync()
    {
        var orders = await orderRepository.GetNotDeliveredAsync();

        return orders
            .Select(MapToDto)
            .ToList();
    }

    private static OrderDto MapToDto(Order order)
    {
        return new OrderDto(
            order.Id,
            order.CustomerId,
            order.RestaurantId,
            order.CreatedAt,
            order.DeliveredAt,
            order.TotalAmount,
            order.Items
                .Select(item => new OrderItemDto(
                    item.Id,
                    item.OrderId,
                    item.DishId,
                    item.Quantity))
                .ToList());
    }
}