namespace Museum.Generator;

/// <summary>
/// Настройки генератора билетов
/// </summary>
public sealed class GeneratorOptions
{
    /// <summary>
    /// Наименьший номер экскурсии, на который создаётся билет
    /// </summary>
    public int MinTourId { get; set; } = 1;

    /// <summary>
    /// Наибольший номер экскурсии, на который создаётся билет
    /// </summary>
    public int MaxTourId { get; set; } = 11;

    /// <summary>
    /// Пауза между отправкой билетов в миллисекундах
    /// </summary>
    public int IntervalMilliseconds { get; set; } = 1000;
}
