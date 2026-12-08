using EnterpriseDevelopment.Application.Interfaces;
using EnterpriseDevelopment.Application.Repositories;
using EnterpriseDevelopment.Contracts.DTOs.Dishes;
using EnterpriseDevelopment.Domain.Entities;

namespace EnterpriseDevelopment.Application.Services;

/// <summary>
/// Сервис для управления блюдами
/// </summary>
public class DishService(
    IDishRepository repository,
    ICategoryRepository categoryRepository,
    IRestaurantRepository restaurantRepository,
    IOrderRepository orderRepository) : IDishService
{
    /// <summary>
    /// Асинхронно получает все блюда
    /// </summary>
    /// <returns>Коллекция блюд</returns>
    public async Task<List<DishDto>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var dishes = await repository.GetAllAsync(cancellationToken);

        return dishes.Select(ToDto).ToList();
    }

    /// <summary>
    /// Асинхронно получает блюдо по идентификатору
    /// </summary>
    /// <param name="id">Идентификатор блюда</param>
    /// <returns>Данные блюда или null</returns>
    public async Task<DishDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var dish = await repository.GetByIdAsync(id, cancellationToken);

        return dish is null ? null : ToDto(dish);
    }

    /// <summary>
    /// Асинхронно создаёт новое блюдо
    /// </summary>
    /// <param name="dto">Данные нового блюда</param>
    /// <returns>Данные созданного блюда</returns>
    public async Task<DishDto> CreateAsync(CreateDishDto dto, CancellationToken cancellationToken = default)
    {
        var (category, restaurant) = await ValidateAsync(
            dto.Name,
            dto.Weight,
            dto.Price,
            dto.CategoryId,
            dto.RestaurantId,
            cancellationToken);

        var dish = new Dish
        {
            Name = dto.Name,
            Weight = dto.Weight,
            Price = dto.Price,
            CategoryId = dto.CategoryId,
            RestaurantId = dto.RestaurantId,
            Category = category,
            Restaurant = restaurant
        };

        var createdDish = await repository.AddAsync(dish, cancellationToken);

        return ToDto(createdDish);
    }

    /// <summary>
    /// Асинхронно обновляет существующее блюдо
    /// </summary>
    /// <param name="id">Идентификатор блюда</param>
    /// <param name="dto">Новые данные блюда</param>
    /// <returns>true, если блюдо обновлено, иначе false</returns>
    public async Task<bool> UpdateAsync(int id, UpdateDishDto dto, CancellationToken cancellationToken = default)
    {
        var dish = await repository.GetByIdAsync(id, cancellationToken);

        if (dish is null)
        {
            return false;
        }

        var (category, restaurant) = await ValidateAsync(
            dto.Name,
            dto.Weight,
            dto.Price,
            dto.CategoryId,
            dto.RestaurantId,
            cancellationToken);

        dish.Name = dto.Name;
        dish.Weight = dto.Weight;
        dish.Price = dto.Price;
        dish.CategoryId = dto.CategoryId;
        dish.RestaurantId = dto.RestaurantId;
        dish.Category = category;
        dish.Restaurant = restaurant;

        await repository.UpdateAsync(dish, cancellationToken);

        return true;
    }

    /// <summary>
    /// Асинхронно удаляет блюдо
    /// </summary>
    /// <param name="id">Идентификатор блюда</param>
    /// <returns>true, если блюдо существовало, иначе false</returns>
    public async Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        var dish = await repository.GetByIdAsync(id, cancellationToken);

        if (dish is null)
        {
            return false;
        }

        var orders = await orderRepository.GetAllAsync(cancellationToken);

        if (orders.Any(order =>
            order.Dishes.Any(orderedDish => orderedDish.Id == id)))
        {
            throw new InvalidOperationException(
                "Нельзя удалить блюдо, которое входит в заказ");
        }

        await repository.DeleteAsync(dish, cancellationToken);

        return true;
    }

    private static DishDto ToDto(Dish dish)
    {
        return new DishDto(
            dish.Id,
            dish.Name,
            dish.Weight,
            dish.Price,
            dish.CategoryId,
            dish.RestaurantId);
    }

    private async Task<(DishCategory Category, Restaurant Restaurant)> ValidateAsync(
        string name,
        int weight,
        decimal price,
        int categoryId,
        int restaurantId,
        CancellationToken cancellationToken)
    {
        ValidateFields(name, weight, price);

        var category = await categoryRepository.GetByIdAsync(categoryId, cancellationToken)
            ?? throw new KeyNotFoundException(
                "Категория блюда не найдена");

        var restaurant = await restaurantRepository.GetByIdAsync(restaurantId, cancellationToken)
            ?? throw new KeyNotFoundException(
                "Ресторан блюда не найден");

        return (category, restaurant);
    }

    private static void ValidateFields(
        string name,
        int weight,
        decimal price)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException(
                "Название блюда не может быть пустым");
        }

        if (weight <= 0)
        {
            throw new ArgumentException(
                "Вес блюда должен быть положительным");
        }

        if (price <= 0)
        {
            throw new ArgumentException(
                "Цена блюда должна быть положительной");
        }
    }
}
