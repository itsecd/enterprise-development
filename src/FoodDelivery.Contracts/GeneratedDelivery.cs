namespace FoodDelivery.Contracts;

/// <summary>Один заказ со всеми связанными данными. Идентификаторы сущностей назначает сервер.</summary>
public sealed record GeneratedDelivery(
    Guid MessageId,
    ClientCreateUpdateDto Client,
    RestaurantCreateUpdateDto Restaurant,
    CategoryCreateUpdateDto Category,
    DishCreateUpdateDto Dish,
    OrderCreateUpdateDto Order,
    OrderItemCreateUpdateDto Item)
{
    /// <summary>Тема JetStream для публикации заказов.</summary>
    public const string Subject = "food-delivery.orders.generate";
}
