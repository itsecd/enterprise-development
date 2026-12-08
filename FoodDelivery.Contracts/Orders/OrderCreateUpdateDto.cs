namespace FoodDelivery.Contracts.Orders;

/// <summary>
/// DTO для создания или обновления заказа.
/// </summary>
/// <param name="ClientId">Идентификатор клиента, оформляющего заказ.</param>
/// <param name="RestaurantId">Идентификатор ресторана, в котором оформляется заказ.</param>
/// <param name="OrderDateTime">Дата и время оформления заказа.</param>
/// <param name="DeliveryDateTime">Дата и время доставки заказа (если заказ уже доставлен).</param>
/// <param name="DishIds">Список идентификаторов блюд, входящих в заказ.</param>
public record OrderCreateUpdateDto(
    int ClientId,
    int RestaurantId,
    DateTime OrderDateTime,
    DateTime? DeliveryDateTime,
    IReadOnlyList<int> DishIds);