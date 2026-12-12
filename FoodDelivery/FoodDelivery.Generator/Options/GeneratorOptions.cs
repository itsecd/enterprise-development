using System.ComponentModel.DataAnnotations;

namespace FoodDelivery.Generator.Options;

/// <summary>
/// Настройки генерации заказов
/// </summary>
public sealed class GeneratorOptions
{
    public const string SectionName = "Generator";

    /// <summary>
    /// Количество заказов в одной пачке
    /// </summary>
    [Range(1, 1000)]
    public int BatchSize { get; set; } = 10;

    /// <summary>
    /// Общее количество генерируемых заказов
    /// </summary>
    [Range(1, int.MaxValue)]
    public int PayloadLimit { get; set; } = 100;

    /// <summary>
    /// Интервал между отправками пачек в секундах
    /// </summary>
    [Range(1, 3600)]
    public int WaitTime { get; set; } = 5;
}