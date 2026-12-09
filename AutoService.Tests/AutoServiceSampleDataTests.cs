using AutoService.Domain;

namespace AutoService.Tests;

/// <summary>Проверяет объём и связи демонстрационных данных.</summary>
public class AutoServiceSampleDataTests
{
    private readonly AutoServiceDataContext _context = AutoServiceSampleData.Create();

    [Fact]
    public void Create_IncludesAtLeastTenUniqueIdsPerEntityType()
    {
        AssertSeedIds([.. _context.Cars.Select(car => car.Id)]);
        AssertSeedIds([.. _context.Clients.Select(client => client.Id)]);
        AssertSeedIds([.. _context.Mechanics.Select(mechanic => mechanic.Id)]);
        AssertSeedIds([.. _context.WorkTypes.Select(workType => workType.Id)]);
        AssertSeedIds([.. _context.Orders.Select(order => order.Id)]);
    }

    [Fact]
    public void Create_LinksOrdersToClientsCarsMechanicsAndWorkTypes()
    {
        Assert.All(_context.Orders, order =>
        {
            Assert.Contains(order.Client, _context.Clients);
            Assert.Contains(order.Car, _context.Cars);
            Assert.Contains(order.Car, order.Client.Cars);
            Assert.Contains(order.Mechanic, _context.Mechanics);
            Assert.All(order.WorkTypes, workType => Assert.Contains(workType, _context.WorkTypes));
        });
    }

    private static void AssertSeedIds(int[] ids)
    {
        Assert.True(ids.Length >= 10);
        Assert.Equal(ids.Length, ids.Distinct().Count());
    }
}
