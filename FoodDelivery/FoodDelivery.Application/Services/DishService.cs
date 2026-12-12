using FoodDelivery.Contracts.Dtos;
using FoodDelivery.Contracts.Interfaces;
using FoodDelivery.Domain.Entities;
using FoodDelivery.Domain.Interfaces;

namespace FoodDelivery.Application.Services;

/// <summary>
/// Управляет позициями меню и связывает блюда с их категориями
/// </summary>
/// <param name="repository">Репозиторий блюд</param>
/// <param name="categoryRepository">Репозиторий категорий блюд</param>
/// <param name="restaurantRepository">Репозиторий ресторанов</param>
public sealed class DishService(
    IDishRepository repository,
    IDishCategoryRepository categoryRepository,
    IRestaurantRepository restaurantRepository) : IDishService
{
    /// <summary>
    /// Возвращает все блюда из каталога
    /// </summary>
    /// <returns>Список блюд</returns>
    public async Task<IReadOnlyList<DishDto>> GetAllAsync() =>
        (await repository.GetAllAsync()).Select(Map).ToList();

    /// <summary>
    /// Находит блюдо по идентификатору
    /// </summary>
    /// <param name="id">Идентификатор блюда</param>
    /// <returns>Данные блюда</returns>
    public async Task<DishDto?> GetByIdAsync(int id) =>
        await repository.GetByIdAsync(id) is { } x ? Map(x) : null;

    /// <summary>
    /// Создаёт новое блюдо и привязывает его к категории и ресторану
    /// </summary>
    /// <param name="dto">Параметры нового блюда</param>
    /// <returns>Созданное блюдо</returns>
    public async Task<DishDto> CreateAsync(CreateDishDto dto)
    {
        var category = await categoryRepository.GetByIdAsync(dto.CategoryId)
            ?? throw new ArgumentException("Категория блюда не найдена");

        var restaurant = await restaurantRepository.GetByIdAsync(dto.RestaurantId)
            ?? throw new ArgumentException("Ресторан не найден");

        var entity = new Dish
        {
            RestaurantId = dto.RestaurantId,
            Restaurant = restaurant,
            Name = dto.Name,
            Weight = dto.Weight,
            Price = dto.Price,
            CategoryId = dto.CategoryId,
            Category = category
        };

        await repository.AddAsync(entity);
        return Map(entity);
    }

    /// <summary>
    /// Обновляет характеристики и категорию существующего блюда
    /// </summary>
    /// <param name="id">Идентификатор блюда</param>
    /// <param name="dto">Обновлённые данные блюда</param>
    /// <returns>Статус нахождения и обновления блюда</returns>
    public async Task<bool> UpdateAsync(int id, CreateDishDto dto)
    {
        var existing = await repository.GetByIdAsync(id);
        if (existing is null) return false;

        var category = await categoryRepository.GetByIdAsync(dto.CategoryId)
            ?? throw new ArgumentException("Категория блюда не найдена");

        var restaurant = await restaurantRepository.GetByIdAsync(dto.RestaurantId)
            ?? throw new ArgumentException("Ресторан не найден");

        existing.RestaurantId = dto.RestaurantId;
        existing.Restaurant = restaurant;
        existing.Name = dto.Name;
        existing.Weight = dto.Weight;
        existing.Price = dto.Price;
        existing.CategoryId = dto.CategoryId;
        existing.Category = category;

        await repository.UpdateAsync(existing);
        return true;
    }

    /// <summary>
    /// Удаляет блюдо по идентификатору
    /// </summary>
    /// <param name="id">Идентификатор блюда</param>
    /// <returns>Статус удаления блюда</returns>
    public async Task<bool> DeleteAsync(int id)
    {
        var existing = await repository.GetByIdAsync(id);
        if (existing is null) return false;

        await repository.DeleteAsync(id);
        return true;
    }

    /// <summary>
    /// Формирует объект блюда из доменной сущности
    /// </summary>
    private static DishDto Map(Dish x) =>
        new(x.Id, x.RestaurantId, x.Name, x.Weight, x.Price, x.CategoryId);
}