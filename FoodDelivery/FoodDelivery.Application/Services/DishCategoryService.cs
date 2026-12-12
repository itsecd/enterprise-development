using FoodDelivery.Contracts.Dtos;
using FoodDelivery.Contracts.Interfaces;
using FoodDelivery.Domain.Entities;
using FoodDelivery.Domain.Interfaces;

namespace FoodDelivery.Application.Services;

/// <summary>
/// Управляет категориями блюд в меню ресторанов
/// </summary>
/// <param name="repository">Репозиторий категорий блюд</param>
public sealed class DishCategoryService(IDishCategoryRepository repository) : IDishCategoryService
{
    /// <summary>
    /// Возвращает список всех категорий блюд
    /// </summary>
    /// <returns>Список категорий блюд</returns>
    public async Task<IReadOnlyList<DishCategoryDto>> GetAllAsync() =>
        (await repository.GetAllAsync()).Select(Map).ToList();

    /// <summary>
    /// Находит категорию блюд по идентификатору
    /// </summary>
    /// <param name="id">Идентификатор категории</param>
    /// <returns>Категория блюд</returns>
    public async Task<DishCategoryDto?> GetByIdAsync(int id) =>
        await repository.GetByIdAsync(id) is { } x ? Map(x) : null;

    /// <summary>
    /// Добавляет новую категорию блюд
    /// </summary>
    /// <param name="dto">Данные новой категории</param>
    /// <returns>Созданная категория блюд</returns>
    public async Task<DishCategoryDto> CreateAsync(CreateDishCategoryDto dto)
    {
        var entity = new DishCategory { Name = dto.Name };
        await repository.AddAsync(entity);
        return Map(entity);
    }

    /// <summary>
    /// Переименовывает существующую категорию блюд
    /// </summary>
    /// <param name="id">Идентификатор категории</param>
    /// <param name="dto">Новые данные категории</param>
    /// <returns>Статус обновления категории</returns>
    public async Task<bool> UpdateAsync(int id, CreateDishCategoryDto dto)
    {
        var existing = await repository.GetByIdAsync(id);
        if (existing is null) return false;
        existing.Name = dto.Name;
        await repository.UpdateAsync(existing);
        return true;
    }

    /// <summary>
    /// Удаляет категорию блюд по идентификатору
    /// </summary>
    /// <param name="id">Идентификатор категории</param>
    /// <returns>Статус удаления категории</returns>
    public async Task<bool> DeleteAsync(int id)
    {
        var existing = await repository.GetByIdAsync(id);
        if (existing is null) return false;
        await repository.DeleteAsync(id);
        return true;
    }

    /// <summary>
    /// Преобразует сущность категории блюд в объект ответа
    /// </summary>
    private static DishCategoryDto Map(DishCategory x) => new(x.Id, x.Name);
}