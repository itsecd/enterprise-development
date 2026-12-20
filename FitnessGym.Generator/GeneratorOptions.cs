namespace FitnessGym.Generator;

/// <summary>
/// Настройки генерации и отправки записей на занятия
/// </summary>
public sealed class GeneratorOptions
{
    /// <summary>
    /// Имя секции конфигурации
    /// </summary>
    public const string SectionName = "Generator";

    /// <summary>
    /// Количество отправляемых пакетов
    /// </summary>
    public int BatchCount { get; init; } = 4;

    /// <summary>
    /// Количество записей в одном пакете
    /// </summary>
    public int BatchSize { get; init; } = 5;

    /// <summary>
    /// Пауза между пакетами в миллисекундах
    /// </summary>
    public int DelayMilliseconds { get; init; } = 300;

    /// <summary>
    /// Количество попыток подключения к серверу
    /// </summary>
    public int RetryAttempts { get; init; } = 10;

    /// <summary>
    /// Пауза между попытками подключения в миллисекундах
    /// </summary>
    public int RetryDelayMilliseconds { get; init; } = 2000;

    /// <summary>
    /// Адрес сервера, принимающего сгенерированные записи
    /// </summary>
    public string ServerAddress { get; init; } = string.Empty;
}
