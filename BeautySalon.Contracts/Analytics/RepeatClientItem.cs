/// <summary>
/// Информация о повторных записях клиента.
/// </summary>
public class RepeatClientItem
{
    /// <summary>
    /// Идентификатор клиента.
    /// </summary>
    public int ClientId { get; set; }
    /// <summary>
    /// ФИО клиента.
    /// </summary>
    public required string ClientName { get; set; }
    /// <summary>
    /// Количество повторных записей.
    /// </summary>
    public int RepeatCount { get; set; }
}