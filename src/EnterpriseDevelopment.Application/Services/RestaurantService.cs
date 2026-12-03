using EnterpriseDevelopment.Application.Interfaces;
using EnterpriseDevelopment.Application.Repositories;
using EnterpriseDevelopment.Contracts.DTOs.Restaurants;
using EnterpriseDevelopment.Domain.Entities;

namespace EnterpriseDevelopment.Application.Services;

/// <summary>
/// Сервис для управления ресторанами
/// </summary>
public class RestaurantService(
    IRestaurantRepository repository,
    IDishRepository dishRepository,
    IOrderRepository orderRepository) : IRestaurantService
{
    /// <summary>
    /// Асинхронно получает все рестораны
    /// </summary>
    /// <returns>Коллекция ресторанов</returns>
    public async Task<List<RestaurantDto>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var restaurants = await repository.GetAllAsync(cancellationToken);

        return restaurants.Select(ToDto).ToList();
    }

    /// <summary>
    /// Асинхронно получает ресторан по идентификатору
    /// </summary>
    /// <param name="id">Идентификатор ресторана</param>
    /// <returns>Данные ресторана или null</returns>
    public async Task<RestaurantDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var restaurant = await repository.GetByIdAsync(id, cancellationToken);

        return restaurant is null ? null : ToDto(restaurant);
    }

    /// <summary>
    /// Асинхронно создаёт новый ресторан
    /// </summary>
    /// <param name="dto">Данные нового ресторана</param>
    /// <returns>Данные созданного ресторана</returns>
    public async Task<RestaurantDto> CreateAsync(CreateRestaurantDto dto, CancellationToken cancellationToken = default)
    {
        Validate(dto.Name, dto.Address, dto.Rating, dto.OpeningTime, dto.ClosingTime);

        var restaurant = new Restaurant
        {
            Name = dto.Name,
            Address = dto.Address,
            Rating = dto.Rating,
            OpeningTime = dto.OpeningTime,
            ClosingTime = dto.ClosingTime
        };

        var createdRestaurant = await repository.AddAsync(restaurant, cancellationToken);

        return ToDto(createdRestaurant);
    }

    /// <summary>
    /// Асинхронно обновляет существующий ресторан
    /// </summary>
    /// <param name="id">Идентификатор ресторана</param>
    /// <param name="dto">Новые данные ресторана</param>
    /// <returns>true, если ресторан обновлён, иначе false</returns>
    public async Task<bool> UpdateAsync(int id, UpdateRestaurantDto dto, CancellationToken cancellationToken = default)
    {
        var restaurant = await repository.GetByIdAsync(id, cancellationToken);

        if (restaurant is null)
        {
            return false;
        }

        Validate(dto.Name, dto.Address, dto.Rating, dto.OpeningTime, dto.ClosingTime);

        restaurant.Name = dto.Name;
        restaurant.Address = dto.Address;
        restaurant.Rating = dto.Rating;
        restaurant.OpeningTime = dto.OpeningTime;
        restaurant.ClosingTime = dto.ClosingTime;

        await repository.UpdateAsync(restaurant, cancellationToken);

        return true;
    }

    /// <summary>
    /// Асинхронно удаляет ресторан без связанных блюд и заказов
    /// </summary>
    /// <param name="id">Идентификатор ресторана</param>
    /// <returns>true, если ресторан удалён, иначе false</returns>
    public async Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        var restaurant = await repository.GetByIdAsync(id, cancellationToken);

        if (restaurant is null)
        {
            return false;
        }

        var dishes = await dishRepository.GetAllAsync(cancellationToken);

        if (dishes.Any(dish => dish.RestaurantId == id))
        {
            return false;
        }

        var orders = await orderRepository.GetAllAsync(cancellationToken);

        if (orders.Any(order => order.RestaurantId == id))
        {
            return false;
        }

        await repository.DeleteAsync(restaurant, cancellationToken);

        return true;
    }

    private static RestaurantDto ToDto(Restaurant restaurant)
    {
        return new RestaurantDto(
            restaurant.Id,
            restaurant.Name,
            restaurant.Address,
            restaurant.Rating,
            restaurant.OpeningTime,
            restaurant.ClosingTime);
    }

    private static void Validate(
        string name,
        string address,
        double rating,
        TimeOnly openingTime,
        TimeOnly closingTime)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("Название ресторана не может быть пустым");
        }

        if (string.IsNullOrWhiteSpace(address))
        {
            throw new ArgumentException("Адрес ресторана не может быть пустым");
        }

        if (rating < 0 || rating > 5 || double.IsNaN(rating))
        {
            throw new ArgumentException("Рейтинг ресторана должен быть от 0 до 5");
        }

        if (openingTime >= closingTime)
        {
            throw new ArgumentException("Время открытия должно быть раньше времени закрытия");
        }
    }
}
