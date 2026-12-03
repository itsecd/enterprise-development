namespace FoodDelivery.Application.Contracts.Dto.Analytics;

/// <summary>
/// DTO информации о ресторане и количестве его заказов
/// </summary>
public class RestaurantOrderCountDto
{
    /// <summary>
    /// Идентификатор ресторана
    /// </summary>
    public int RestaurantId { get; set; }

    /// <summary>
    /// Название ресторана
    /// </summary>
    public required string RestaurantName { get; set; }

    /// <summary>
    /// Количество заказов ресторана
    /// </summary>
    public int OrderCount { get; set; }
}
