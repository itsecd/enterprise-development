/// <summary>
/// Информация о временном промежутке.
/// </summary>
public class GapItem
{
    /// <summary>
    /// Время начала "окошка".
    /// </summary>
    public DateTime From { get; set; }
    /// <summary>
    /// Время окончания "окошка".
    /// </summary>
    public DateTime To { get; set; }
    /// <summary>
    /// Длительность "окошка".
    /// </summary>
    public int DurationMinutes { get; set; }
}