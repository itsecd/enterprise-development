namespace CarWash.Generator;

/// <summary>
/// Настройки генератора контрактов (секция "Generator" в appsettings.json)
/// </summary>
public class GeneratorOptions
{
    /// <summary>
    /// Имя секции в конфигурации
    /// </summary>
    public const string SectionName = "Generator";

    /// <summary>
    /// Сколько контрактов отправлять за один раз
    /// </summary>
    public int BatchSize { get; set; } = 5;

    /// <summary>
    /// Пауза между отправками пачек контрактов, секунды
    /// </summary>
    public int IntervalSeconds { get; set; } = 10;

    /// <summary>
    /// Сколько разных клиентов существует в генераторе (из них случайно выбираются заказчики,
    /// поэтому клиенты и автомобили повторяются)
    /// </summary>
    public int ClientPoolSize { get; set; } = 30;

    /// <summary>
    /// Количество боксов мойки
    /// </summary>
    public int BoxCount { get; set; } = 5;
}
