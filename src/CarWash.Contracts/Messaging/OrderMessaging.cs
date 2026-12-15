namespace CarWash.Contracts.Messaging;

/// <summary>
/// Общие для генератора и сервера имена, связанные с брокером сообщений NATS
/// </summary>
public static class OrderMessaging
{
    /// <summary>
    /// Имя ресурса NATS в оркестраторе Aspire (по нему сервисы получают строку подключения)
    /// </summary>
    public const string NatsResourceName = "nats";

    /// <summary>
    /// Имя потока JetStream, в котором хранятся контракты заказов
    /// </summary>
    public const string StreamName = "ORDERS";

    /// <summary>
    /// Тема (subject), в которую публикуются контракты заказов
    /// </summary>
    public const string Subject = "carwash.orders";

    /// <summary>
    /// Имя постоянного (durable) потребителя на стороне сервера
    /// </summary>
    public const string ConsumerName = "carwash-api";
}
