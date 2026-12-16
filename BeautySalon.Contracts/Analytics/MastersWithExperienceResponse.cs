namespace BeautySalon.Contracts.Analytics;

/// <summary>
/// Ответ со списком мастеров и их стажем.
/// </summary>
public class MastersWithExperienceResponse
{
    /// <summary>
    /// Минимальный запрошенный стаж.
    /// </summary>
    public int MinYears { get; set; }
    /// <summary>
    /// Количество найденных мастеров.
    /// </summary>
    public int Count { get; set; }
    /// <summary>
    /// Список мастеров.
    /// </summary>
    public IEnumerable<MasterExperienceItem> Masters { get; set; } = [];
}