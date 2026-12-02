namespace CarWash.Domain;

/// <summary>
/// Количество посещений клиента, рассчитанное по числу его заказов
/// </summary>
public sealed record CustomerVisitCount(int CustomerId, int VisitCount);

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