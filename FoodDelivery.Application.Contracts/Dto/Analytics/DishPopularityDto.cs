namespace FoodDelivery.Application.Contracts.Dto.Analytics;

/// <summary>
/// DTO популярности блюда в доставленных заказах
/// </summary>
public class DishPopularityDto
{
    /// <summary>
    /// Идентификатор блюда
    /// </summary>
    public int DishId { get; set; }

    /// <summary>
    /// Название блюда
    /// </summary>
    public required string DishName { get; set; }

    /// <summary>
    /// Общее количество заказанных порций
    /// </summary>
    public int TotalQuantity { get; set; }
}
