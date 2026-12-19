using BeautySalon.Contracts.Messaging;

namespace BeautySalon.Generator;

/// <summary>
/// Настройки генерации и публикации записей.
/// </summary>
public sealed class GeneratorOptions
{
    /// <summary>
    /// Адреса брокеров Kafka.
    /// </summary>
    public string BootstrapServers { get; set; } = string.Empty;

    /// <summary>
    /// Топик записей на приём.
    /// </summary>
    public string Topic { get; set; } = AppointmentTopic.Name;

    /// <summary>
    /// Количество записей в одном запуске.
    /// </summary>
    public int Count { get; set; } = 20;

    /// <summary>
    /// Пауза между успешно отправленными записями в секундах.
    /// </summary>
    public int IntervalSeconds { get; set; } = 5;

    /// <summary>
    /// Пауза перед повторной отправкой в секундах.
    /// </summary>
    public int RetryDelaySeconds { get; set; } = 5;

    /// <summary>
    /// Таймаут одной попытки публикации в секундах.
    /// </summary>
    public int MessageTimeoutSeconds { get; set; } = 30;

    /// <summary>
    /// Зерно генератора случайных данных.
    /// </summary>
    public int Seed { get; set; } = 20261201;

    /// <summary>
    /// Идентификаторы клиентов из начальных данных.
    /// </summary>
    public int[] ClientIds { get; set; } = [.. Enumerable.Range(1, 10)];

    /// <summary>
    /// Идентификаторы мастеров из начальных данных.
    /// </summary>
    public int[] MasterIds { get; set; } = [.. Enumerable.Range(1, 10)];

    /// <summary>
    /// Идентификаторы услуг из начальных данных.
    /// </summary>
    public int[] ServiceIds { get; set; } = [.. Enumerable.Range(1, 10)];
}
