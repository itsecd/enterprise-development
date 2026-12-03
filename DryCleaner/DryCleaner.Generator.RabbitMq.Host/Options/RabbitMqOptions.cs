using System.ComponentModel.DataAnnotations;

namespace DryCleaner.Generator.RabbitMq.Host.Options;

/// <summary>
/// Настройки отправки заказов через RabbitMQ.
/// </summary>
public class RabbitMqOptions
{
    /// <summary>
    /// Имя очереди заказов.
    /// </summary>
    [Required]
    public string QueueName { get; set; } = string.Empty;
}
