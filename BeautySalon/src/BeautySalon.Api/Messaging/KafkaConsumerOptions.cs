using BeautySalon.Contracts.Messaging;

namespace BeautySalon.Api.Messaging;

/// <summary>
/// Настройки получения записей из Kafka.
/// </summary>
public sealed class KafkaConsumerOptions
{
    /// <summary>
    /// Включает фонового консьюмера.
    /// </summary>
    public bool Enabled { get; set; }

    /// <summary>
    /// Адреса брокеров Kafka.
    /// </summary>
    public string BootstrapServers { get; set; } = string.Empty;

    /// <summary>
    /// Топик записей на приём.
    /// </summary>
    public string Topic { get; set; } = AppointmentTopic.Name;

    /// <summary>
    /// Группа консьюмеров API.
    /// </summary>
    public string GroupId { get; set; } = "beautysalon-api";

    /// <summary>
    /// Пауза перед повторным подключением в секундах.
    /// </summary>
    public int RetryDelaySeconds { get; set; } = 5;
}
