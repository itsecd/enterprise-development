namespace FoodDelivery.Api.Messaging;

/// <summary>
/// Хранит состояние готовности потребителя NATS
/// </summary>
public sealed class NatsConsumerState
{
    private volatile bool _isReady;

    /// <summary>
    /// Признак готовности к получению сообщений
    /// </summary>
    public bool IsReady
    {
        get => _isReady;
        set => _isReady = value;
    }
}