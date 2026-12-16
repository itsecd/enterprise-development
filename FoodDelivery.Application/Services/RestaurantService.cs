using FoodDelivery.Application.Contracts.Dto;
using FoodDelivery.Application.Contracts.Interfaces;
using FoodDelivery.Application.Mapping;
using FoodDelivery.Domain.Interfaces;
using FoodDelivery.Domain.Model;

namespace FoodDelivery.Application.Services;

/// <summary>
/// Служба для CRUD-операций над ресторанами
/// </summary>
public class RestaurantService(
    IRepository<Restaurant, int> restaurantRepository,
    IRepository<Dish, int> dishRepository,
    IRepository<Order, int> orderRepository) : IRestaurantService
{
    /// <summary>
    /// Создание новой записи
    /// </summary>
    public async Task<RestaurantDto> Create(RestaurantCreateUpdateDto dto)
    {
        var restaurant = new Restaurant
        {
            Name = dto.Name,
            Address = dto.Address,
            Rating = dto.Rating,
            WorkingHours = dto.WorkingHours
        };

        var created = await restaurantRepository.Create(restaurant);
        return created.ToDto();
    }

    /// <summary>
    /// Получение записи по идентификатору
    /// </summary>
    public async Task<RestaurantDto?> Get(int dtoId)
    {
        var restaurant = await restaurantRepository.Read(dtoId);
        return restaurant?.ToDto();
    }

    /// <summary>
    /// Получение списка всех записей
    /// </summary>
    public async Task<IList<RestaurantDto>> GetAll()
    {
        var restaurants = await restaurantRepository.ReadAll();
        return [.. restaurants.Select(restaurant => restaurant.ToDto())];
    }

    /// <summary>
    /// Обновление существующей записи
    /// </summary>
    public async Task<RestaurantDto> Update(RestaurantCreateUpdateDto dto, int dtoId)
    {
        var existing = await restaurantRepository.Read(dtoId)
            ?? throw new KeyNotFoundException($"Ресторан с идентификатором {dtoId} не найден");

        existing.Name = dto.Name;
        existing.Address = dto.Address;
        existing.Rating = dto.Rating;
        existing.WorkingHours = dto.WorkingHours;

        var updated = await restaurantRepository.Update(existing);
        return updated.ToDto();
    }

    /// <summary>
    /// Удаление записи по идентификатору
    /// </summary>
    public async Task<bool> Delete(int dtoId)
    {
        return await restaurantRepository.Delete(dtoId);
    }

    /// <summary>
    /// Получение списка блюд
    /// </summary>
    public async Task<IList<DishDto>> GetDishes(int restaurantId)
    {
        var dishes = await dishRepository.ReadAll();
        return [.. dishes.Where(dish => dish.RestaurantId == restaurantId).Select(dish => dish.ToDto())];
    }

    /// <summary>
    /// Получение списка заказов
    /// </summary>
    public async Task<IList<OrderDto>> GetOrders(int restaurantId)
    {
        var orders = await orderRepository.ReadAll();
        return [.. orders.Where(order => order.RestaurantId == restaurantId).Select(order => order.ToDto())];
    }
}
