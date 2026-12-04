using Microsoft.Extensions.Logging;
using FoodDelivery.Contracts.Orders;
using FoodDelivery.Domain.Entities;
using FoodDelivery.Domain.Repositories;

namespace FoodDelivery.Application.Services;

/// <summary>
/// Сервис управления заказами.
/// </summary>
public class OrderService(
    IRepository<Order> orderRepo,
    IRepository<Client> clientRepo,
    IRepository<Restaurant> restaurantRepo,
    IRepository<Dish> dishRepo,
    ILogger<OrderService> logger) : IOrderService
{
    public async Task<IReadOnlyList<OrderDto>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var orders = await orderRepo.GetAllAsync(cancellationToken);
        return [.. orders.Select(MapToDto)];
    }

    public async Task<OrderDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var order = await orderRepo.GetByIdAsync(id, cancellationToken);
        return order is null ? null : MapToDto(order);
    }

    public async Task<OrderDto> CreateAsync(OrderCreateUpdateDto dto, CancellationToken cancellationToken = default)
    {
        var (client, restaurant, dishes) = await ValidateAndResolveOrderEntitiesAsync(dto, cancellationToken);

        var entity = new Order
        {
            ClientId = dto.ClientId,
            Client = client,
            RestaurantId = dto.RestaurantId,
            Restaurant = restaurant,
            OrderDateTime = dto.OrderDateTime,
            DeliveryDateTime = dto.DeliveryDateTime,
            TotalPrice = dishes.Sum(d => d.Price),
            Dishes = dishes
        };

        var created = await orderRepo.CreateAsync(entity, cancellationToken);
        logger.LogInformation("Создан заказ с Id = {Id} для ресторана {RestaurantId}", created.Id, created.RestaurantId);
        return MapToDto(created);
    }

    public async Task<bool> UpdateAsync(int id, OrderCreateUpdateDto dto, CancellationToken cancellationToken = default)
    {
        var existing = await orderRepo.GetByIdAsync(id, cancellationToken);
        if (existing is null)
            return false;

        var (client, restaurant, dishes) = await ValidateAndResolveOrderEntitiesAsync(dto, cancellationToken);

        existing.ClientId = dto.ClientId;
        existing.Client = client;
        existing.RestaurantId = dto.RestaurantId;
        existing.Restaurant = restaurant;
        existing.OrderDateTime = dto.OrderDateTime;
        existing.DeliveryDateTime = dto.DeliveryDateTime;
        existing.TotalPrice = dishes.Sum(d => d.Price);
        existing.Dishes = dishes;

        var result = await orderRepo.UpdateAsync(existing, cancellationToken);
        logger.LogInformation("Обновлён заказ с Id = {Id}", id);
        return result;
    }

    public async Task DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        await orderRepo.DeleteAsync(id, cancellationToken);
        logger.LogInformation("Удалён заказ с Id = {Id}", id);
    }

    private async Task<(Client Client, Restaurant Restaurant, List<Dish> Dishes)> ValidateAndResolveOrderEntitiesAsync(
        OrderCreateUpdateDto dto,
        CancellationToken cancellationToken)
    {
        if (dto.DishIds is null || dto.DishIds.Count == 0)
            throw new ArgumentException("Заказ должен содержать хотя бы одно блюдо.");

        if (dto.DeliveryDateTime.HasValue && dto.DeliveryDateTime.Value < dto.OrderDateTime)
            throw new ArgumentException("Время доставки не может быть раньше времени оформления заказа.");

        var client = await clientRepo.GetByIdAsync(dto.ClientId, cancellationToken)
            ?? throw new ArgumentException($"Клиент с Id = {dto.ClientId} не найден.");

        var restaurant = await restaurantRepo.GetByIdAsync(dto.RestaurantId, cancellationToken)
            ?? throw new ArgumentException($"Ресторан с Id = {dto.RestaurantId} не найден.");

        var resolvedDishes = new List<Dish>();
        foreach (var dishId in dto.DishIds)
        {
            var dish = await dishRepo.GetByIdAsync(dishId, cancellationToken)
                ?? throw new ArgumentException($"Блюдо с Id = {dishId} не найдено.");

            if (dish.RestaurantId != dto.RestaurantId)
                throw new ArgumentException(
                    $"Блюдо «{dish.Name}» (Id = {dish.Id}) принадлежит ресторану Id = {dish.RestaurantId}, а заказ оформляется в ресторан Id = {dto.RestaurantId}.");

            resolvedDishes.Add(dish);
        }

        return (client, restaurant, resolvedDishes);
    }

    private static OrderDto MapToDto(Order o) => new(
        o.Id,
        o.ClientId,
        o.RestaurantId,
        o.OrderDateTime,
        o.DeliveryDateTime,
        o.TotalPrice,
        [.. o.Dishes.Select(d => d.Id)]);
}