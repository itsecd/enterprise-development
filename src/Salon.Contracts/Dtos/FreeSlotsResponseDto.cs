namespace Salon.Contracts.Dtos;

/// <summary>
/// Ответ API со списком свободных окон выбранного мастера.
/// </summary>
public class FreeSlotsResponseDto
{
    /// <summary>ФИО мастера.</summary>
    public string Master { get; set; } = string.Empty;

    /// <summary>Количество найденных окон.</summary>
    public int Count { get; set; }

    /// <summary>Список окон.</summary>
    public List<FreeSlotDto> Windows { get; set; } = [];
}