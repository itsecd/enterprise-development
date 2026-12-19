namespace FoodDelivery.Contracts;

/// <summary>
/// Данные заказа.
/// </summary>
/// <param name="ClientId">Идентификатор клиента.</param>
/// <param name="RestaurantId">Идентификатор ресторана.</param>
/// <param name="CreatedAt">Дата и время создания заказа.</param>
/// <param name="DeliveredAt">Дата и время доставки заказа.</param>
/// <param name="TotalAmount">Полная стоимость заказа.</param>
public record OrderCreateUpdateDto(
    int ClientId,
    int RestaurantId,
    DateTimeOffset CreatedAt,
    DateTimeOffset DeliveredAt,
    decimal TotalAmount);
