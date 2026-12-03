using System.ComponentModel.DataAnnotations;

namespace DryCleaner.Infrastructure.RabbitMq.Options;

/// <summary>
/// Настройки получения заказов из RabbitMQ.
/// </summary>
public class RabbitMqOptions
{
    /// <summary>
    /// Имя очереди заказов.
    /// </summary>
    [Required]
    public string QueueName { get; set; } = string.Empty;

    /// <summary>
    /// Пауза перед повторной обработкой сообщения в секундах.
    /// </summary>
    [Range(1, int.MaxValue)]
    public int RetryDelay { get; set; } = 5;
}
