using CarWash.Domain;
using Microsoft.EntityFrameworkCore;

namespace CarWash.Infrastructure.EfCore.Repositories;

/// <summary>
/// EF Core репозиторий для аналитических запросов
/// </summary>
public class AnalyticsEfCoreRepository(CarWashDbContext context)
    : IAnalyticsRepository
{
    /// <inheritdoc />
    public Task<List<CustomerVisitCount>> GetTopFiveCustomersByVisitCount()
        => context.Orders
            .GroupBy(order => order.Car.CustomerId)
            .Select(group => new
            {
                CustomerId = group.Key,
                VisitCount = group.Count()
            })
            .OrderByDescending(item => item.VisitCount)
            .ThenBy(item => item.CustomerId)
            .Take(5)
            .Select(item => new CustomerVisitCount(item.CustomerId, item.VisitCount))
            .ToListAsync();

    /// <inheritdoc />
    public Task<List<int>> GetCarsCurrentlyAtCarWash()
    {
        var now = DateTime.Now;

        return GetOrderTimings()
            .Where(order => order.StartTime <= now && now < order.EndTime)
            .Select(order => order.CarId)
            .Distinct()
            .ToListAsync();
    }

    /// <inheritdoc />
    public Task<List<int>> GetTopPopularProcedures()
        => context.Orders
            .GroupBy(order => order.ProcedureId)
            .Select(group => new
            {
                ProcedureId = group.Key,
                OrderCount = group.Count()
            })
            .OrderByDescending(item => item.OrderCount)
            .ThenBy(item => item.ProcedureId)
            .Take(5)
            .Select(item => item.ProcedureId)
            .ToListAsync();

    /// <inheritdoc />
    public async Task<DateTime> GetWashBoxReleaseTime(int washBoxNumber)
    {
        var endTime = await GetOrderTimings()
            .Where(order => order.WashBoxNumber == washBoxNumber)
            .MaxAsync(order => (DateTime?)order.EndTime);

        return endTime ?? DateTime.Now;
    }

    /// <inheritdoc />
    public Task<decimal> CalculateProcedureRevenue(int procedureId)
        => context.Orders
            .Where(order => order.ProcedureId == procedureId)
            .SumAsync(order => order.Procedure.Price);

    private IQueryable<OrderTiming> GetOrderTimings()
    => context.Orders.Select(order => new OrderTiming
    {
        CarId = order.CarId,
        WashBoxNumber = order.WashBoxNumber,
        StartTime = order.StartTime,
        EndTime = CarWashDbContext.AddNanoseconds(
            order.StartTime.AddMilliseconds(
                EF.Functions.DateDiffMillisecond(TimeSpan.Zero, order.Procedure.Duration)),
            order.Procedure.Duration.Microseconds * 1_000
                + order.Procedure.Duration.Nanoseconds)
    });
}