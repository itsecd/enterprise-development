namespace Salon.Contracts.Dtos;

/// <summary>
/// Ответ API со списком опытных мастеров.
/// </summary>
public class ExperiencedMastersResponseDto
{
    /// <summary>Запрошенный минимальный стаж.</summary>
    public int MinYears { get; set; }

    /// <summary>Количество найденных мастеров.</summary>
    public int Count { get; set; }

    /// <summary>Список мастеров.</summary>
    public List<ExperiencedMasterDto> Masters { get; set; } = [];
}