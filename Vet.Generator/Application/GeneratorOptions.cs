namespace Vet.Generator.Application;

/// <summary>
/// Настройки генератора записей на приём
/// </summary>
public sealed class GeneratorOptions
{
    /// <summary>
    /// Интервал между пакетами в секундах
    /// </summary>
    public int IntervalSeconds { get; set; } = 2;

    /// <summary>
    /// Количество записей в пакете
    /// </summary>
    public int BatchSize { get; set; } = 5;

    /// <summary>
    /// Идентификаторы питомцев для генерации
    /// </summary>
    public int[] PetIds { get; set; } = [1, 2, 3];

    /// <summary>
    /// Идентификаторы ветеринаров для генерации
    /// </summary>
    public int[] VeterinarianIds { get; set; } = [1, 2, 3];
}
