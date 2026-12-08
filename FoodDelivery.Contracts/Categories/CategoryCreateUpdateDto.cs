namespace FoodDelivery.Contracts.Categories;

/// <summary>
/// Данные для создания или обновления категории блюд.
/// </summary>
/// <param name="Name">Название категории блюд.</param>
public record CategoryCreateUpdateDto(string Name);