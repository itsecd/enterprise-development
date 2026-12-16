namespace FoodDelivery.Application.Contracts.Dto;

/// <summary>
/// DTO для создания или обновления категории блюд
/// </summary>
public class DishCategoryCreateUpdateDto
{
    /// <summary>
    /// Наименование категории
    /// </summary>
    public required string Name { get; set; }
}
