using System.ComponentModel.DataAnnotations;

namespace DryCleaner.Generator.Options;

/// <summary>
/// Настройки генерации заказов.
/// </summary>
public class GeneratorOptions
{
    /// <summary>
    /// Количество заказов в одном пакете.
    /// </summary>
    [Range(1, int.MaxValue)]
    public int BatchSize { get; set; }

    /// <summary>
    /// Общее количество отправляемых заказов.
    /// </summary>
    [Range(1, int.MaxValue)]
    public int PayloadLimit { get; set; }

    /// <summary>
    /// Пауза между отправками пакетов в секундах.
    /// </summary>
    [Range(0, int.MaxValue)]
    public int WaitTime { get; set; }

    /// <summary>
    /// Пауза перед повторной отправкой пакета в секундах.
    /// </summary>
    [Range(1, int.MaxValue)]
    public int RetryDelay { get; set; } = 5;

    /// <summary>
    /// Максимальное количество повторных отправок пакета после первой попытки.
    /// </summary>
    [Range(0, int.MaxValue)]
    public int MaxRetryCount { get; set; } = 3;

    /// <summary>
    /// Идентификаторы существующих клиентов.
    /// </summary>
    [Required]
    [MinLength(1)]
    public int[] ClientIds { get; set; } = [];

    /// <summary>
    /// Идентификаторы существующих изделий.
    /// </summary>
    [Required]
    [MinLength(1)]
    public int[] ProductIds { get; set; } = [];
}
