using AutoService.Domain;

namespace AutoService.Tests;

/// <summary>Проверяет результаты запросов на фиксированном наборе данных.</summary>
public class AutoServiceTests
{
    private static DateTime ReferenceDate { get; } = new(2026, 9, 30);

    private readonly AutoServiceDataContext _context = AutoServiceSampleData.Create();
    private readonly AutoServiceQueries _queries;

    public AutoServiceTests()
    {
        _queries = new(_context);
    }

    [Fact]
    public void GetMechanicsByWorkType_ReturnsMatchingMechanics()
    {
        var engineDiagnostics = _context.WorkTypes.Single(workType => workType.Id == 5);

        var mechanics = _queries.GetMechanicsByWorkType(engineDiagnostics);

        Assert.Equal([2, 7], mechanics.Select(mechanic => mechanic.Id));
    }

    [Fact]
    public void GetClientsByMechanic_ReturnsDistinctClientsInNameOrder()
    {
        var mechanic = _context.Mechanics.Single(mechanic => mechanic.Id == 1);

        var clients = _queries.GetClientsByMechanic(mechanic);

        Assert.Equal([2, 1, 3], clients.Select(client => client.Id));
    }

    [Fact]
    public void GetRepeatClientsLastMonth_ReturnsExactCountsWithinInclusiveDateRange()
    {
        var repeatClients = _queries.GetRepeatClientsLastMonth(ReferenceDate);

        Assert.Collection(
            repeatClients.OrderBy(entry => entry.Key.Id),
            entry => Assert.Equal((1, 3), (entry.Key.Id, entry.Value)),
            entry => Assert.Equal((6, 2), (entry.Key.Id, entry.Value)),
            entry => Assert.Equal((7, 2), (entry.Key.Id, entry.Value)),
            entry => Assert.Equal((8, 2), (entry.Key.Id, entry.Value)));
    }

    [Fact]
    public void GetTotalOrderCost_ReturnsSumOfWorkCosts()
    {
        var order = _context.Orders.Single(order => order.Id == 4);

        var cost = _queries.GetTotalOrderCost(order);

        Assert.Equal(8500m, cost);
    }

    [Fact]
    public void GetTop5FrequentWorkTypes_ReturnsExactRankingWithTiesInIdOrder()
    {
        var workTypes = _queries.GetTop5FrequentWorkTypes();

        Assert.Equal([1, 2, 3, 5, 4], workTypes.Select(workType => workType.Id));
    }
}
