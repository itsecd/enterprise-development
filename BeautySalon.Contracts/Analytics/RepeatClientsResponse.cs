namespace BeautySalon.Contracts.Analytics;

/// <summary>
/// Ответ со списком клиентов с повторными записями.
/// </summary>
public class RepeatClientsResponse
{
    /// <summary>
    /// Количество дней в анализируемом периоде.
    /// </summary>
    public int PeriodDays { get; set; }
    /// <summary>
    /// Общее количество клиентов, имеющих более одной записи за период.
    /// </summary>
    public int ClientsWithRepeats { get; set; }
    /// <summary>
    /// Детальная информация по каждому клиенту с повторными записями.
    /// </summary>
    public IEnumerable<RepeatClientItem> Details { get; set; } = [];
}