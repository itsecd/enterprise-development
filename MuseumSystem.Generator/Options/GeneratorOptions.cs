using System.ComponentModel.DataAnnotations;

namespace MuseumSystem.Generator.Options;

/// <summary>
/// Настройки сервиса генерации контрактов билетов
/// </summary>
public class GeneratorOptions
{
    /// <summary>
    /// Имя раздела конфигурации с настройками генератора
    /// </summary>
    public const string SectionName = "Generator";

    /// <summary>
    /// Количество контрактов в одной пачке
    /// </summary>
    [Range(1, int.MaxValue, ErrorMessage = "Размер пачки должен быть больше нуля")]
    public int BatchSize { get; set; } = 5;

    /// <summary>
    /// Общее количество контрактов, после отправки которых генератор останавливается
    /// </summary>
    [Range(1, int.MaxValue, ErrorMessage = "Общее количество контрактов должно быть больше нуля")]
    public int PayloadLimit { get; set; } = 20;

    /// <summary>
    /// Пауза между отправками пачек в секундах
    /// </summary>
    [Range(0, int.MaxValue, ErrorMessage = "Пауза не может быть отрицательной")]
    public int WaitTimeSeconds { get; set; } = 3;

    /// <summary>
    /// Запускать генерацию автоматически при старте приложения
    /// </summary>
    public bool RunOnStartup { get; set; }

    /// <summary>
    /// Максимальный идентификатор экскурсии, который попадает в контракт
    /// </summary>
    [Range(1, int.MaxValue, ErrorMessage = "Максимальный идентификатор экскурсии должен быть больше нуля")]
    public int MaxExcursionId { get; set; } = 12;

    /// <summary>
    /// Максимальный идентификатор посетителя, который попадает в контракт
    /// </summary>
    [Range(1, int.MaxValue, ErrorMessage = "Максимальный идентификатор посетителя должен быть больше нуля")]
    public int MaxVisitorId { get; set; } = 12;
}