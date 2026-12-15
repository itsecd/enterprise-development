namespace FoodDelivery.Contracts.Orders;

/// <summary>
/// DTO заказа для возврата клиенту.
/// </summary>
/// <param name="Id">Идентификатор заказа.</param>
/// <param name="ClientId">Идентификатор клиента, оформившего заказ.</param>
/// <param name="RestaurantId">Идентификатор ресторана, в котором оформлен заказ.</param>
/// <param name="OrderDateTime">Дата и время оформления заказа.</param>
/// <param name="DeliveryDateTime">Дата и время доставки заказа (если заказ уже доставлен).</param>
/// <param name="TotalPrice">Итоговая стоимость заказа.</param>
/// <param name="DishIds">Список идентификаторов блюд в заказе.</param>
public record OrderDto(
    int Id,
    int ClientId,
    int RestaurantId,
    DateTime OrderDateTime,
    DateTime? DeliveryDateTime,
    decimal TotalPrice,
    IReadOnlyList<int> DishIds);