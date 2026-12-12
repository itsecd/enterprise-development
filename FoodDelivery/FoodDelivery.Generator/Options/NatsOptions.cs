using System.ComponentModel.DataAnnotations;
using FoodDelivery.Contracts.Messaging;

namespace FoodDelivery.Generator.Options;

/// <summary>
/// Настройки отправки сообщений через NATS
/// </summary>
public sealed class NatsOptions
{
    public const string SectionName = "Nats";

    /// <summary>
    /// Канал отправки заказов
    /// </summary>
    [Required]
    public string Subject { get; set; } =
        NatsSubjects.CreateOrders;

    /// <summary>
    /// Максимальное количество попыток подключения
    /// </summary>
    [Range(1, 100)]
    public int MaxAttempts { get; set; } = 10;

    /// <summary>
    /// Начальная задержка перед повторной попыткой
    /// </summary>
    [Range(1, 60)]
    public int RetryDelay { get; set; } = 2;

    /// <summary>
    /// Максимальная задержка между попытками
    /// </summary>
    [Range(1, 300)]
    public int MaxRetryDelay { get; set; } = 30;

    /// <summary>
    /// Тайм-аут одной попытки в секундах
    /// </summary>
    [Range(1, 300)]
    public int Timeout { get; set; } = 5;
}