namespace FoodDelivery.Contracts.Categories;

/// <summary>
/// Категория блюд в меню.
/// </summary>
/// <param name="Id">Идентификатор категории блюд.</param>
/// <param name="Name">Название категории блюд.</param>
public record CategoryDto(int Id, string Name);