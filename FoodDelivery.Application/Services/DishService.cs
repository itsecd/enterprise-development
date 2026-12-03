using FoodDelivery.Application.Contracts.Dto;
using FoodDelivery.Application.Contracts.Interfaces;
using FoodDelivery.Application.Mapping;
using FoodDelivery.Domain.Interfaces;
using FoodDelivery.Domain.Model;

namespace FoodDelivery.Application.Services;

/// <summary>
/// Служба для CRUD-операций над блюдами
/// </summary>
public class DishService(
    IRepository<Dish, int> dishRepository,
    IRepository<DishCategory, int> categoryRepository,
    IRepository<Restaurant, int> restaurantRepository) : IApplicationService<DishDto, DishCreateUpdateDto, int>
{
    /// <summary>
    /// Создание новой записи
    /// </summary>
    public async Task<DishDto> Create(DishCreateUpdateDto dto)
    {
        var category = await categoryRepository.Read(dto.CategoryId)
            ?? throw new KeyNotFoundException($"Категория блюд с идентификатором {dto.CategoryId} не найдена");

        var restaurant = await restaurantRepository.Read(dto.RestaurantId)
            ?? throw new KeyNotFoundException($"Ресторан с идентификатором {dto.RestaurantId} не найден");

        var dish = new Dish
        {
            Name = dto.Name,
            Weight = dto.Weight,
            Price = dto.Price,
            CategoryId = category.Id,
            RestaurantId = restaurant.Id
        };

        var created = await dishRepository.Create(dish);
        return created.ToDto();
    }

    /// <summary>
    /// Получение записи по идентификатору
    /// </summary>
    public async Task<DishDto?> Get(int dtoId)
    {
        var dish = await dishRepository.Read(dtoId);
        return dish?.ToDto();
    }

    /// <summary>
    /// Получение списка всех записей
    /// </summary>
    public async Task<IList<DishDto>> GetAll()
    {
        var dishes = await dishRepository.ReadAll();
        return [.. dishes.Select(dish => dish.ToDto())];
    }

    /// <summary>
    /// Обновление существующей записи
    /// </summary>
    public async Task<DishDto> Update(DishCreateUpdateDto dto, int dtoId)
    {
        var existing = await dishRepository.Read(dtoId)
            ?? throw new KeyNotFoundException($"Блюдо с идентификатором {dtoId} не найдено");

        var category = await categoryRepository.Read(dto.CategoryId)
            ?? throw new KeyNotFoundException($"Категория блюд с идентификатором {dto.CategoryId} не найдена");

        var restaurant = await restaurantRepository.Read(dto.RestaurantId)
            ?? throw new KeyNotFoundException($"Ресторан с идентификатором {dto.RestaurantId} не найден");

        existing.Name = dto.Name;
        existing.Weight = dto.Weight;
        existing.Price = dto.Price;
        existing.CategoryId = category.Id;
        existing.RestaurantId = restaurant.Id;

        var updated = await dishRepository.Update(existing);
        return updated.ToDto();
    }

    /// <summary>
    /// Удаление записи по идентификатору
    /// </summary>
    public async Task<bool> Delete(int dtoId)
    {
        return await dishRepository.Delete(dtoId);
    }
}
