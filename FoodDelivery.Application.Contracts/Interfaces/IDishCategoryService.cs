using FoodDelivery.Application.Contracts.Dto;

namespace FoodDelivery.Application.Contracts.Interfaces;

/// <summary>
/// Интерфейс службы приложения для работы с категориями блюд
/// </summary>
public interface IDishCategoryService : IApplicationService<DishCategoryDto, DishCategoryCreateUpdateDto, int>
{
    /// <summary>
    /// Получить список блюд указанной категории
    /// </summary>
    public Task<IList<DishDto>> GetDishes(int categoryId);
}
