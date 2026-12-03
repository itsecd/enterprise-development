namespace FoodDelivery.Application.Contracts.Dto;

/// <summary>
/// DTO для создания или обновления блюда
/// </summary>
public class DishCreateUpdateDto
{
    /// <summary>
    /// Название блюда
    /// </summary>
    public required string Name { get; set; }

    /// <summary>
    /// Вес блюда в граммах
    /// </summary>
    public required int Weight { get; set; }

    /// <summary>
    /// Цена блюда
    /// </summary>
    public required decimal Price { get; set; }

    /// <summary>
    /// Идентификатор категории блюда
    /// </summary>
    public int CategoryId { get; set; }

    /// <summary>
    /// Идентификатор ресторана
    /// </summary>
    public int RestaurantId { get; set; }
}
