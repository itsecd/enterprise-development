namespace BeautySalon.Contracts.Analytics;

/// <summary>
/// Ответ с информацией об окошках мастера.
/// </summary>
public class MasterGapsResponse
{
    /// <summary>
    /// Идентификатор мастера.
    /// </summary>
    public int MasterId { get; set; }
    /// <summary>
    /// ФИО мастера.
    /// </summary>
    public required string MasterName { get; set; }
    /// <summary>
    /// Общее количество "окошек".
    /// </summary>
    public int GapsCount { get; set; }
    /// <summary>
    /// Информационное сообщение.
    /// </summary>
    public string? Message { get; set; }
    /// <summary>
    /// Список временных промежутков между записями мастера.
    /// </summary>
    public IEnumerable<GapItem> Gaps { get; set; } = [];
}