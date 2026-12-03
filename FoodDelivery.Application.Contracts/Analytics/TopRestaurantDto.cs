using FoodDelivery.Application.Contracts.Restaurants;

namespace FoodDelivery.Application.Contracts.Analytics;

/// <summary>
/// Аналитический DTO ресторана с количеством оформленных заказов.
/// </summary>
public class TopRestaurantDto
{
    /// <summary>
    /// Информация о ресторане.
    /// </summary>
    public required RestaurantDto Restaurant { get; set; }

    /// <summary>
    /// Количество заказов в ресторане.
    /// </summary>
    public int OrderCount { get; set; }
}
