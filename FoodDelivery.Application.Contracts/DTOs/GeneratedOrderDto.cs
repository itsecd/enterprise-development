namespace FoodDelivery.Application.Contracts.DTOs;

/// <summary>
/// Сгенерированный заказ, передаваемый через брокер сообщений
/// </summary>
/// <param name="CustomerId">Идентификатор клиента, оформившего заказ</param>
/// <param name="RestaurantId">Идентификатор ресторана</param>
/// <param name="CreatedAt">Дата и время создания заказа</param>
/// <param name="DeliveredAt">Дата и время доставки (null означает - заказ ещё не доставлен)</param>
/// <param name="Items">Позиции заказа</param>
public sealed record GeneratedOrderDto(
    int CustomerId,
    int RestaurantId,
    DateTime CreatedAt,
    DateTime? DeliveredAt,
    IReadOnlyList<GeneratedOrderItemDto> Items);
