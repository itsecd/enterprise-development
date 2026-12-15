namespace FoodDelivery.Contracts.Analytics;

/// <summary>
/// DTO заказа с минимальной длительностью доставки.
/// </summary>
/// <param name="OrderId">Идентификатор заказа.</param>
/// <param name="DeliveryDurationMinutes">Длительность доставки в минутах.</param>
/// <param name="OrderDateTime">Дата и время оформления заказа.</param>
/// <param name="DeliveryDateTime">Дата и время доставки заказа.</param>
public record MinDeliveryOrderDto(
    int OrderId,
    double DeliveryDurationMinutes,
    DateTime OrderDateTime,
    DateTime DeliveryDateTime);