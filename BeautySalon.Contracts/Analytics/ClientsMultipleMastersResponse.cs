namespace BeautySalon.Contracts.Analytics;

/// <summary>
/// Ответ со списком клиентов, ходящих к нескольким мастерам.
/// </summary>
public class ClientsMultipleMastersResponse
{
    /// <summary>
    /// Общее количество клиентов, записанных к нескольким мастерам.
    /// </summary>
    public int Count { get; set; }
    /// <summary>
    /// Список клиентов, записанных к нескольким мастерам, отсортированный по дате рождения.
    /// </summary>
    public IEnumerable<ClientMultipleMastersItem> Clients { get; set; } = [];
}