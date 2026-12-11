namespace VetClinic.Generator;

/// <summary>
/// Настройки периодической генерации контрактов
/// </summary>
public sealed class GenerationOptions
{
    /// <summary>
    /// Пауза между пачками в секундах
    /// </summary>
    public int IntervalSeconds { get; init; } = 5;

    /// <summary>
    /// Сколько контрактов отправлять за одну пачку
    /// </summary>
    public int BatchSize { get; init; } = 1;
}
