namespace CarWash.Generator;

/// <summary>
/// Параметры генерации заказов автомойки.
/// </summary>
internal sealed class GeneratorOptions
{
    /// <summary>
    /// Интервал между попытками создания заказа в секундах.
    /// </summary>
    public int IntervalSeconds { get; init; }

    /// <summary>
    /// Количество боксов на автомойке.
    /// </summary>
    public int BoxCount { get; init; }
}
