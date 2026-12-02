using CarWash.Application.Contracts;
using CarWash.Domain;

namespace CarWash.Application.Services;

/// <summary>
/// Аналитическая служба автомойки
/// </summary>
public class AnalyticsService(IAnalyticsRepository repository) : IAnalyticsService
{
    /// <inheritdoc />
    public async Task<List<TopCustomerDto>> GetTopFiveCustomersByVisitCount()
    {
        var customers = await repository.GetTopFiveCustomersByVisitCount();

        return customers
            .Select(customer => new TopCustomerDto(customer.CustomerId, customer.VisitCount))
            .ToList();
    }

    /// <inheritdoc />
    public Task<List<int>> GetCarsCurrentlyAtCarWash()
        => repository.GetCarsCurrentlyAtCarWash();

    /// <inheritdoc />
    public Task<List<int>> GetTopPopularProcedures()
        => repository.GetTopPopularProcedures();

    /// <inheritdoc />
    public Task<DateTime> GetWashBoxReleaseTime(int washBoxNumber)
        => repository.GetWashBoxReleaseTime(washBoxNumber);

    /// <inheritdoc />
    public Task<decimal> CalculateProcedureRevenue(int procedureId)
        => repository.CalculateProcedureRevenue(procedureId);
}