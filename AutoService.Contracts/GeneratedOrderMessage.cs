namespace AutoService.Contracts;

/// <summary>Заказ от генератора и идентификатор для защиты от повторной доставки.</summary>
public sealed record GeneratedOrderMessage
{
    /// <summary>Идентификатор сообщения, сохраняемый при повторной публикации.</summary>
    public required Guid MessageId { get; init; }

    /// <summary>Автомобиль, клиент, механик, виды работ и даты заказа.</summary>
    public required OrderInput Order { get; init; }
}
