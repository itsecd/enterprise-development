using System.ComponentModel.DataAnnotations;

namespace BeautySalon.Generator.Options;

/// <summary>
/// Параметры генерации записей
/// </summary>
public class GeneratorOptions
{
    /// <summary>
    /// Название секции в конфигурации
    /// </summary>
    public const string SectionName = "Generator";

    /// <summary>
    /// Количество записей в одной пачке
    /// </summary>
    [Range(1, int.MaxValue, ErrorMessage = "Generator:BatchSize должен быть больше 0")]
    public int BatchSize { get; set; }

    /// <summary>
    /// Общее количество записей, которое нужно отправить
    /// </summary>
    [Range(1, int.MaxValue, ErrorMessage = "Generator:PayloadLimit должен быть больше 0")]
    public int PayloadLimit { get; set; }

    /// <summary>
    /// Пауза между отправкой пачек в секундах
    /// </summary>
    [Range(0, int.MaxValue, ErrorMessage = "Generator:WaitTime не может быть отрицательным")]
    public int WaitTime { get; set; }
}
