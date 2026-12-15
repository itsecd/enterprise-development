using EnterpriseDevelopment.Application.Interfaces;
using EnterpriseDevelopment.Application.Repositories;
using EnterpriseDevelopment.Application.Exceptions;
using EnterpriseDevelopment.Contracts.DTOs.Orders;
using EnterpriseDevelopment.Domain.Entities;

namespace EnterpriseDevelopment.Application.Services;

/// <summary>
/// Сервис для управления заказами
/// </summary>
public class OrderService(
    IOrderRepository repository,
    IClientRepository clientRepository,
    IRestaurantRepository restaurantRepository,
    IDishRepository dishRepository) : IOrderService
{
    /// <summary>
    /// Асинхронно получает все заказы
    /// </summary>
    /// <returns>Коллекция заказов</returns>
    public async Task<List<OrderDto>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var orders = await repository.GetAllAsync(cancellationToken);

        return orders.Select(ToDto).ToList();
    }

    /// <summary>
    /// Асинхронно получает заказ по идентификатору
    /// </summary>
    /// <param name="id">Идентификатор заказа</param>
    /// <returns>Данные заказа или null</returns>
    public async Task<OrderDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var order = await repository.GetByIdAsync(id, cancellationToken);

        return order is null ? null : ToDto(order);
    }

    /// <summary>
    /// Асинхронно создаёт новый заказ
    /// </summary>
    /// <param name="dto">Данные нового заказа</param>
    /// <returns>Данные созданного заказа</returns>
    public async Task<OrderDto> CreateAsync(CreateOrderDto dto, CancellationToken cancellationToken = default)
    {
        var (client, restaurant, dishes) = await ValidateAsync(
            dto.ClientId,
            dto.RestaurantId,
            dto.DishIds,
            dto.CreatedAt,
            dto.DeliveredAt,
            cancellationToken);

        var order = new Order
        {
            ClientId = dto.ClientId,
            RestaurantId = dto.RestaurantId,
            Client = client,
            Restaurant = restaurant,
            Dishes = dishes,
            CreatedAt = dto.CreatedAt,
            DeliveredAt = dto.DeliveredAt
        };

        var createdOrder = await repository.AddAsync(order, cancellationToken);

        return ToDto(createdOrder);
    }

    /// <summary>
    /// Асинхронно обновляет существующий заказ
    /// </summary>
    /// <param name="id">Идентификатор заказа</param>
    /// <param name="dto">Новые данные заказа</param>
    /// <returns>true, если заказ обновлён, иначе false</returns>
    public async Task<bool> UpdateAsync(int id, UpdateOrderDto dto, CancellationToken cancellationToken = default)
    {
        var order = await repository.GetByIdAsync(id, cancellationToken);

        if (order is null)
        {
            return false;
        }

        var (client, restaurant, dishes) = await ValidateAsync(
            dto.ClientId,
            dto.RestaurantId,
            dto.DishIds,
            dto.CreatedAt,
            dto.DeliveredAt,
            cancellationToken);

        order.ClientId = dto.ClientId;
        order.RestaurantId = dto.RestaurantId;
        order.Client = client;
        order.Restaurant = restaurant;
        order.Dishes = dishes;
        order.CreatedAt = dto.CreatedAt;
        order.DeliveredAt = dto.DeliveredAt;

        await repository.UpdateAsync(order, cancellationToken);

        return true;
    }

    /// <summary>
    /// Асинхронно удаляет заказ
    /// </summary>
    /// <param name="id">Идентификатор заказа</param>
    /// <returns>true, если заказ существовал, иначе false</returns>
    public async Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        var order = await repository.GetByIdAsync(id, cancellationToken);

        if (order is null)
        {
            return false;
        }

        await repository.DeleteAsync(order, cancellationToken);

        return true;
    }

    private static OrderDto ToDto(Order order)
    {
        return new OrderDto(
            order.Id,
            order.ClientId,
            order.RestaurantId,
            order.Dishes.Select(dish => dish.Id).ToList(),
            order.CreatedAt,
            order.DeliveredAt,
            order.TotalAmount,
            order.DeliveryTime);
    }

    private async Task<(Client Client, Restaurant Restaurant, List<Dish> Dishes)>
        ValidateAsync(
            int clientId,
            int restaurantId,
            List<int> dishIds,
            DateTimeOffset createdAt,
            DateTimeOffset? deliveredAt,
            CancellationToken cancellationToken)
    {
        var client = await clientRepository.GetByIdAsync(clientId, cancellationToken)
            ?? throw new KeyNotFoundException("Клиент не найден");

        var restaurant = await restaurantRepository.GetByIdAsync(restaurantId, cancellationToken)
            ?? throw new KeyNotFoundException("Ресторан не найден");

        if (dishIds is null || dishIds.Count == 0)
        {
            throw new ArgumentException(
                "Заказ должен содержать хотя бы одно блюдо");
        }

        var dishes = new List<Dish>();

        foreach (var dishId in dishIds)
        {
            var dish = await dishRepository.GetByIdAsync(dishId, cancellationToken)
                ?? throw new KeyNotFoundException(
                    $"Блюдо с идентификатором {dishId} не найдено");

            if (dish.RestaurantId != restaurantId)
            {
                throw new OrderDishRestaurantMismatchException(
                    "Все блюда заказа должны принадлежать выбранному ресторану");
            }

            dishes.Add(dish);
        }

        if (deliveredAt < createdAt)
        {
            throw new ArgumentException(
                "Дата доставки не может быть раньше даты создания заказа");
        }

        return (client, restaurant, dishes);
    }
}
