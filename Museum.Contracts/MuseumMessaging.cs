namespace Museum.Contracts;

/// <summary>
/// Общие настройки обмена сообщениями между генератором и сервером.
/// </summary>
public static class MuseumMessaging
{
    /// <summary>Имя подключения RabbitMQ в конфигурации.</summary>
    public const string ConnectionName = "rabbitmq";

    /// <summary>Имя очереди с генерируемыми данными.</summary>
    public const string QueueName = "museum.generated-data";
}
