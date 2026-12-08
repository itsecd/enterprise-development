namespace EnterpriseDevelopment.Api.Options;

/// <summary>
/// Настройки публикации каталога в Kafka
/// </summary>
public class CatalogPublicationOptions
{
    /// <summary>
    /// Название топика каталога
    /// </summary>
    public string Topic { get; set; } = string.Empty;

    /// <summary>
    /// Интервал публикации в миллисекундах
    /// </summary>
    public int IntervalMilliseconds { get; set; }
}
