using System.ComponentModel.DataAnnotations;

namespace AutoService.Generator.Options;

/// <summary>
/// Настройки генерации и отправки заказов
/// </summary>
public class GeneratorOptions
{
    /// <summary>
    /// Раздел конфигурации с настройками генератора
    /// </summary>
    public const string SectionName = "Generator";

    /// <summary>
    /// Сколько заказов отправлять за один раз
    /// </summary>
    [Range(1, 100)]
    public int BatchSize { get; set; } = 5;

    /// <summary>
    /// Пауза между пачками в секундах
    /// </summary>
    [Range(1, 3600)]
    public int IntervalSeconds { get; set; } = 10;

    /// <summary>
    /// Максимальное количество заказов за один запуск
    /// </summary>
    [Range(1, 10000)]
    public int TotalLimit { get; set; } = 30;

    /// <summary>
    /// Сколько раз пытаться отправить заказ, если брокер недоступен
    /// </summary>
    [Range(1, 10)]
    public int PublishAttempts { get; set; } = 5;

    /// <summary>
    /// Начальная задержка между попытками в секундах. С каждой попыткой удваивается
    /// </summary>
    [Range(1, 60)]
    public int RetryDelaySeconds { get; set; } = 2;
}
