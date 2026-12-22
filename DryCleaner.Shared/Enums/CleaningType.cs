using System.Text.Json.Serialization;

namespace DryCleaner.Shared.Enums;

/// <summary>
/// Тип чистки
/// </summary>
[JsonConverter(typeof(JsonStringEnumConverter<CleaningType>))]
public enum CleaningType
{
    /// <summary>
    /// Сухая чистка
    /// </summary>
    DryCleaning,
    /// <summary>
    /// Влажная чистка
    /// </summary>
    WetCleaning,
    /// <summary>
    /// Аквачистка
    /// </summary>
    AquaCleaning,
    /// <summary>
    /// Глажка
    /// </summary>
    Ironing
}
