using System.ComponentModel.DataAnnotations;

namespace FitnessClub.Generator;

/// <summary>Параметры работы генератора контрактов записей на занятия.</summary>
public sealed class GeneratorOptions
{
    /// <summary>Имя Kafka-топика для публикации контрактов записей.</summary>
    public string Topic { get; init; } = "fitnessclub-bookings";

    /// <summary>Количество записей в одном пакете.</summary>
    [Range(1, 10000)]
    public int BatchSize { get; init; } = 25;

    /// <summary>Количество пакетов для отправки; ноль — непрерывная генерация.</summary>
    [Range(0, int.MaxValue)]
    public int BatchCount { get; init; } = 1;

    /// <summary>Пауза между отправками пакетов, секунд.</summary>
    [Range(0, 86400)]
    public int IntervalSeconds { get; init; } = 5;

    /// <summary>Начальное значение генератора псевдослучайных чисел Bogus; null — недетерминированно.</summary>
    public int? Seed { get; init; }
}
