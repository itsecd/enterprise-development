using Microsoft.Extensions.Logging;
using FoodDelivery.Contracts.Dishes;
using FoodDelivery.Domain.Entities;
using FoodDelivery.Domain.Repositories;

namespace FoodDelivery.Application.Services;

/// <summary>
/// Сервис для управления блюдами в меню ресторанов.
/// </summary>
public class DishService(
    IRepository<Dish> dishRepo,
    IRepository<DishCategory> categoryRepo,
    IRepository<Restaurant> restaurantRepo,
    IRepository<Order> orderRepo,
    ILogger<DishService> logger) : IDishService
{
    private const decimal MaxDishPrice = 100_000m;

    public async Task<IReadOnlyList<DishDto>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var dishes = await dishRepo.GetAllAsync(cancellationToken);
        return [.. dishes.Select(d => new DishDto(d.Id, d.Name, d.Weight, d.Price, d.CategoryId, d.RestaurantId))];
    }

    public async Task<DishDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var d = await dishRepo.GetByIdAsync(id, cancellationToken);
        return d is null ? null : new DishDto(d.Id, d.Name, d.Weight, d.Price, d.CategoryId, d.RestaurantId);
    }

    public async Task<DishDto> CreateAsync(DishCreateUpdateDto dto, CancellationToken cancellationToken = default)
    {
        var (category, restaurant) = await ValidateAndResolveDishEntitiesAsync(dto, cancellationToken);

        var entity = new Dish
        {
            Name = dto.Name,
            Weight = dto.Weight,
            Price = dto.Price,
            CategoryId = dto.CategoryId,
            Category = category,
            RestaurantId = dto.RestaurantId,
            Restaurant = restaurant
        };

        var created = await dishRepo.CreateAsync(entity, cancellationToken);
        logger.LogInformation("Создано блюдо с Id = {Id}", created.Id);
        return new DishDto(created.Id, created.Name, created.Weight, created.Price, created.CategoryId, created.RestaurantId);
    }

    public async Task<bool> UpdateAsync(int id, DishCreateUpdateDto dto, CancellationToken cancellationToken = default)
    {
        var existing = await dishRepo.GetByIdAsync(id, cancellationToken);
        if (existing is null) return false;

        var (category, restaurant) = await ValidateAndResolveDishEntitiesAsync(dto, cancellationToken);

        existing.Name = dto.Name;
        existing.Weight = dto.Weight;
        existing.Price = dto.Price;
        existing.CategoryId = dto.CategoryId;
        existing.Category = category;
        existing.RestaurantId = dto.RestaurantId;
        existing.Restaurant = restaurant;

        var result = await dishRepo.UpdateAsync(existing, cancellationToken);
        logger.LogInformation("Обновлено блюдо с Id = {Id}", id);
        return result;
    }

    public async Task DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        var existing = await dishRepo.GetByIdAsync(id, cancellationToken)
            ?? throw new KeyNotFoundException($"Блюдо с Id = {id} не найдено.");

        var orders = await orderRepo.GetAllAsync(cancellationToken);
        if (orders.Any(o => o.Dishes.Any(d => d.Id == existing.Id)))
        {
            throw new InvalidOperationException(
                $"Невозможно удалить блюдо «{existing.Name}» (Id = {id}), так как оно используется в существующих заказах.");
        }

        await dishRepo.DeleteAsync(id, cancellationToken);
        logger.LogInformation("Удалено блюдо с Id = {Id}", id);
    }

    private async Task<(DishCategory Category, Restaurant Restaurant)> ValidateAndResolveDishEntitiesAsync(
        DishCreateUpdateDto dto,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(dto.Name))
            throw new ArgumentException("Название блюда не может быть пустым.");

        if (dto.Name.Length > 150)
            throw new ArgumentException("Название блюда не должно превышать 150 символов.");

        if (dto.Weight <= 0)
            throw new ArgumentException("Вес блюда должен быть больше 0 граммов.");

        if (dto.Price <= 0 || dto.Price > MaxDishPrice)
            throw new ArgumentException($"Цена блюда должна быть больше 0 и не превышать {MaxDishPrice}.");

        var category = await categoryRepo.GetByIdAsync(dto.CategoryId, cancellationToken)
            ?? throw new ArgumentException($"Категория блюд с Id = {dto.CategoryId} не найдена.");

        var restaurant = await restaurantRepo.GetByIdAsync(dto.RestaurantId, cancellationToken)
            ?? throw new ArgumentException($"Ресторан с Id = {dto.RestaurantId} не найден.");

        return (category, restaurant);
    }
}