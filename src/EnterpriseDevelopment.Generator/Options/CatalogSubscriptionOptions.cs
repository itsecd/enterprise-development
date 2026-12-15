namespace EnterpriseDevelopment.Generator.Options;

/// <summary>
/// Настройки ожидания актуального каталога из Kafka
/// </summary>
public class CatalogSubscriptionOptions
{
    /// <summary>
    /// Название топика каталога
    /// </summary>
    public string Topic { get; set; } = string.Empty;

    /// <summary>
    /// Префикс группы потребителей, уникальной для каждого запуска генератора
    /// </summary>
    public string GroupIdPrefix { get; set; } = string.Empty;

    /// <summary>
    /// Предельное время ожидания каталога в секундах
    /// </summary>
    public int WaitTimeoutSeconds { get; set; }

    /// <summary>
    /// Задержка между повторными попытками чтения в миллисекундах
    /// </summary>
    public int RetryDelayMilliseconds { get; set; }
}
