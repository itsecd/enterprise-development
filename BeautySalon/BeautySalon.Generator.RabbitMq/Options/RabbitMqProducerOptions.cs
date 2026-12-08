using System.ComponentModel.DataAnnotations;

namespace BeautySalon.Generator.RabbitMq.Options;

/// <summary>
/// Параметры отправки записей в RabbitMQ
/// </summary>
public class RabbitMqProducerOptions
{
    /// <summary>
    /// Название секции в конфигурации
    /// </summary>
    public const string SectionName = "RabbitMq";

    /// <summary>
    /// Название очереди, в которую публикуются записи
    /// </summary>
    [Required]
    public string QueueName { get; set; } = string.Empty;

    /// <summary>
    /// Максимальное число попыток подключения к брокеру
    /// </summary>
    [Range(1, 100)]
    public int ConnectRetryCount { get; set; } = 10;

    /// <summary>
    /// Начальная задержка между попытками подключения
    /// </summary>
    [Range(1, 60)]
    public int ConnectRetryDelaySeconds { get; set; } = 2;
}
