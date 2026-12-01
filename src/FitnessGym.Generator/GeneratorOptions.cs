using System.ComponentModel.DataAnnotations;

namespace FitnessGym.Generator;

public sealed class GeneratorOptions
{
    [Range(1, 100)]
    public int BatchSize { get; init; } = 10;

    /// <summary>Ноль — непрерывная генерация; по умолчанию отправляется один пакет.</summary>
    [Range(0, int.MaxValue)]
    public int BatchCount { get; init; } = 1;

    [Range(0, 86400)]
    public int IntervalSeconds { get; init; } = 5;

    public int? Seed { get; init; }
}
