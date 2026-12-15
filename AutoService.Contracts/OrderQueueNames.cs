namespace AutoService.Contracts;

/// <summary>Имена очередей обмена заказами через RabbitMQ.</summary>
public static class OrderQueueNames
{
    /// <summary>Очередь заказов первой версии контракта.</summary>
    public const string Incoming = "autoservice.orders.v1";

    /// <summary>Очередь сообщений, которые сервер не смог обработать.</summary>
    public const string Rejected = "autoservice.orders.v1.rejected";
}
