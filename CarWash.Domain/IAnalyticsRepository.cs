namespace CarWash.Domain;

/// <summary>
/// Количество посещений клиента, рассчитанное по числу его заказов
/// </summary>
public sealed record CustomerVisitCount(int CustomerId, int VisitCount);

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

/// <summary>
/// Репозиторий аналитических запросов по заказам автомойки
/// </summary>
public interface IAnalyticsRepository
{
    Task<List<CustomerVisitCount>> GetTopFiveCustomersByVisitCount();
    Task<List<int>> GetCarsCurrentlyAtCarWash();
    Task<List<int>> GetTopPopularProcedures();
    Task<DateTime> GetWashBoxReleaseTime(int washBoxNumber);
    Task<decimal> CalculateProcedureRevenue(int procedureId);
}