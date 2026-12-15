namespace FoodDelivery.Application.Contracts.Categories;

/// <summary>
/// Контракт сервиса управления категориями блюд.
/// </summary>
public interface ICategoryService : IApplicationService<CategoryDto, CategoryCreateUpdateDto, int>
{
}
