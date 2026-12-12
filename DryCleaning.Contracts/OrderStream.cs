namespace DryCleaning.Contracts;

/// <summary>Топик заказов. Ключ сообщения — UUID, значение — JSON OrderCreateDto.</summary>
public static class OrderStream
{
    /// <summary>Имя топика в Kafka.</summary>
    public const string Topic = "drycleaning.orders";
}
