using System.ComponentModel.DataAnnotations;

namespace BeautySalon.Infrastructure.RabbitMq;

/// <summary>
/// Параметры получения записей из RabbitMQ
/// </summary>
public class RabbitMqConsumerOptions
{
    /// <summary>
    /// Название секции в конфигурации
    /// </summary>
    public const string SectionName = "RabbitMq";

    /// <summary>
    /// Название очереди, из которой читаются записи
    /// </summary>
    [Required]
    public string QueueName { get; set; } = string.Empty;

    /// <summary>
    /// Сколько неподтверждённых сообщений брокер может выдать консьюмеру одновременно
    /// </summary>
    [Range(1, 1000)]
    public ushort PrefetchCount { get; set; } = 1;

    /// <summary>
    /// Максимальное число попыток подключения к брокеру
    /// </summary>
    [Range(1, 100)]
    public int ConnectRetryCount { get; set; } = 10;

    /// <summary>
    /// Начальная задержка между попытками подключения в секундах
    /// </summary>
    [Range(1, 60)]
    public int ConnectRetryDelaySeconds { get; set; } = 2;
}
