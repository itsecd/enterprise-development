using FoodDelivery.Application.Contracts.Dto;
using FoodDelivery.Application.Contracts.Interfaces;
using FoodDelivery.Application.Mapping;
using FoodDelivery.Domain.Interfaces;
using FoodDelivery.Domain.Model;

namespace FoodDelivery.Application.Services;

/// <summary>
/// Служба для CRUD-операций над категориями блюд
/// </summary>
public class DishCategoryService(
    IRepository<DishCategory, int> categoryRepository,
    IRepository<Dish, int> dishRepository) : IDishCategoryService
{
    /// <summary>
    /// Создание новой записи
    /// </summary>
    public async Task<DishCategoryDto> Create(DishCategoryCreateUpdateDto dto)
    {
        var category = new DishCategory
        {
            Name = dto.Name
        };

        var created = await categoryRepository.Create(category);
        return created.ToDto();
    }

    /// <summary>
    /// Получение записи по идентификатору
    /// </summary>
    public async Task<DishCategoryDto?> Get(int dtoId)
    {
        var category = await categoryRepository.Read(dtoId);
        return category?.ToDto();
    }

    /// <summary>
    /// Получение списка всех записей
    /// </summary>
    public async Task<IList<DishCategoryDto>> GetAll()
    {
        var categories = await categoryRepository.ReadAll();
        return [.. categories.Select(category => category.ToDto())];
    }

    /// <summary>
    /// Обновление существующей записи
    /// </summary>
    public async Task<DishCategoryDto> Update(DishCategoryCreateUpdateDto dto, int dtoId)
    {
        var existing = await categoryRepository.Read(dtoId)
            ?? throw new KeyNotFoundException($"Категория блюд с идентификатором {dtoId} не найдена");

        existing.Name = dto.Name;
        var updated = await categoryRepository.Update(existing);
        return updated.ToDto();
    }

    /// <summary>
    /// Удаление записи по идентификатору
    /// </summary>
    public async Task<bool> Delete(int dtoId)
    {
        return await categoryRepository.Delete(dtoId);
    }

    /// <summary>
    /// Получение списка блюд
    /// </summary>
    public async Task<IList<DishDto>> GetDishes(int categoryId)
    {
        var dishes = await dishRepository.ReadAll();
        return [.. dishes.Where(dish => dish.CategoryId == categoryId).Select(dish => dish.ToDto())];
    }
}
