namespace Salon.Contracts.Dtos;

/// <summary>
/// Свободное окно в расписании мастера.
/// </summary>
public class FreeSlotDto
{
    /// <summary>Время начала свободного окна.</summary>
    public DateTime Start { get; set; }

    /// <summary>Время окончания свободного окна.</summary>
    public DateTime End { get; set; }

    /// <summary>Длительность окна в минутах.</summary>
    public int DurationMinutes { get; set; }
}