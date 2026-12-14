namespace FoodDelivery.Contracts;

/// <summary>Один заказ со всеми связанными данными. Идентификаторы сущностей назначает сервер.</summary>
public sealed record GeneratedDelivery(
    Guid MessageId,
    ClientDto Client,
    RestaurantDto Restaurant,
    CategoryDto Category,
    DishDto Dish,
    OrderDto Order,
    OrderItemDto Item)
{
    /// <summary>Тема NATS для отправки заказа и получения подтверждения.</summary>
    public const string Subject = "food-delivery.orders.generate";
}
