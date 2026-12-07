/// <summary>
/// Информация о популярной услуге.
/// </summary>
public class TopServiceItem
{
    /// <summary>
    /// Идентификатор услуги.
    /// </summary>
    public int ServiceId { get; set; }
    /// <summary>
    /// Название услуги.
    /// </summary>
    public required string ServiceName { get; set; }
    /// <summary>
    /// Категория услуги.
    /// </summary>
    public required string Category { get; set; }
    /// <summary>
    /// Стоимость услуги.
    /// </summary>
    public int AppointmentCount { get; set; }
}