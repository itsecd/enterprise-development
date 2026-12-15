/// <summary>
/// Информация о клиенте у нескольких мастеров.
/// </summary>
public class ClientMultipleMastersItem
{
    /// <summary>
    /// Идентификатор клиента.
    /// </summary>
    public int ClientId { get; set; }
    /// <summary>
    /// ФИО клиента.
    /// </summary>
    public required string FullName { get; set; }
    /// <summary>
    /// Дата рождения клиента.
    /// </summary>
    public DateTime BirthDate { get; set; }
    /// <summary>
    /// Количество различных мастеров у клиента.
    /// </summary>
    public int UniqueMastersCount { get; set; }
}