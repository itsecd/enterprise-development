namespace EnterpriseDevelopment.Api.Options;

/// <summary>
/// Настройки получения сгенерированных заказов из Kafka
/// </summary>
public class KafkaConsumerOptions
{
    /// <summary>
    /// Имя секции конфигурации
    /// </summary>
    public const string SectionName = "Kafka";

    /// <summary>
    /// Признак запуска фоновой службы
    /// </summary>
    public bool Enabled { get; set; }

    /// <summary>
    /// Адреса брокеров из строки подключения Kafka
    /// </summary>
    public string? BootstrapServers { get; set; }

    /// <summary>
    /// Название топика с заказами
    /// </summary>
    public string Topic { get; set; } = string.Empty;

    /// <summary>
    /// Идентификатор группы потребителей
    /// </summary>
    public string GroupId { get; set; } = string.Empty;

    /// <summary>
    /// Максимальное число повторов операции после временной ошибки
    /// </summary>
    public int MaxRetries { get; set; }

    /// <summary>
    /// Задержка между повторными попытками в миллисекундах
    /// </summary>
    public int RetryDelayMilliseconds { get; set; }
}
