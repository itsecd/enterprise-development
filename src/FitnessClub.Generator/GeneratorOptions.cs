using System.ComponentModel.DataAnnotations;

namespace FitnessClub.Generator;

/// <summary>Параметры работы генератора контрактов записей на занятия.</summary>
public sealed class GeneratorOptions
{
    /// <summary>Адрес gRPC-эндпоинта приёма контрактов на стороне API.</summary>
    /// <remarks>По умолчанию берётся из переменных окружения Aspire (service discovery).</remarks>
    public string ApiAddress { get; init; } = string.Empty;

    /// <summary>Количество записей в одном потоке.</summary>
    [Range(1, 10000)]
    public int BatchSize { get; init; } = 25;

    /// <summary>Количество потоков для отправки; ноль — непрерывная генерация.</summary>
    [Range(0, int.MaxValue)]
    public int BatchCount { get; init; } = 1;

    /// <summary>Пауза между отправками потоков, секунд.</summary>
    [Range(0, 86400)]
    public int IntervalSeconds { get; init; } = 5;

    /// <summary>Начальное значение генератора псевдослучайных чисел Bogus; null — недетерминированно.</summary>
    public int? Seed { get; init; }
}
