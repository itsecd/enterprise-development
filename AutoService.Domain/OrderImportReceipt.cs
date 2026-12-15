namespace AutoService.Domain;

/// <summary>Отметка об успешном сохранении заказа из RabbitMQ.</summary>
public sealed class OrderImportReceipt
{
    /// <summary>Идентификатор обработанного сообщения.</summary>
    public required Guid MessageId { get; init; }
}
