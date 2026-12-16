namespace FoodDelivery.Application.Contracts.Dto;

/// <summary>
/// DTO категории блюд
/// </summary>
public class DishCategoryDto
{
    /// <summary>
    /// Идентификатор категории
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Наименование категории
    /// </summary>
    public required string Name { get; set; }
}
