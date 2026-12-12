namespace FoodDelivery.Contracts.Messaging;

/// <summary>
/// Имена каналов обмена сообщениями NATS
/// </summary>
public static class NatsSubjects
{
    /// <summary>
    /// Канал передачи новых заказов
    /// </summary>
    public const string CreateOrders =
        "fooddelivery.orders.create";
}