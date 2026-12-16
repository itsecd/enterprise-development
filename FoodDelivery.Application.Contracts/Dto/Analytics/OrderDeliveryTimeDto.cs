namespace FoodDelivery.Application.Contracts.Dto.Analytics;

/// <summary>
/// DTO информации о времени доставки заказа
/// </summary>
public class OrderDeliveryTimeDto
{
    /// <summary>
    /// Идентификатор заказа
    /// </summary>
    public int OrderId { get; set; }

    /// <summary>
    /// Идентификатор клиента
    /// </summary>
    public int CustomerId { get; set; }

    /// <summary>
    /// Идентификатор ресторана
    /// </summary>
    public int RestaurantId { get; set; }

    /// <summary>
    /// Длительность доставки заказа
    /// </summary>
    public TimeSpan DeliveryDuration { get; set; }
}
