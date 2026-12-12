using FoodDelivery.Domain.Entities;

namespace FoodDelivery.Domain.Interfaces;

/// <summary>
/// Интерфейс репозитория справочника категорий блюд
/// </summary>
public interface IDishCategoryRepository
{
    public Task<IReadOnlyList<DishCategory>> GetAllAsync();
    public Task<DishCategory?> GetByIdAsync(int id);
    public Task AddAsync(DishCategory category);
    public Task UpdateAsync(DishCategory category);
    public Task DeleteAsync(int id);
}