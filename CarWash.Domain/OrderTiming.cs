namespace CarWash.Domain;

/// <summary>
/// Время начала и окончания заказа в моечном боксе
/// </summary>
public sealed class OrderTiming
{
    public int CarId { get; init; }
    public int WashBoxNumber { get; init; }
    public DateTime StartTime { get; init; }
    public DateTime EndTime { get; init; }
}