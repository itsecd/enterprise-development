using AutoService.Domain;
using Microsoft.EntityFrameworkCore;

namespace AutoService.Persistence;

internal sealed class AnalyticsRepository(AutoServiceDbContext db) : IAnalyticsRepository
{
    public async Task<IReadOnlyList<Mechanic>> ListMechanicsAsync(
        Specialization specialization, CancellationToken cancellationToken)
    {
        return await db.Mechanics.AsNoTracking().Where(mechanic => mechanic.Specialization == specialization)
            .OrderBy(mechanic => mechanic.Id).ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<Client>> ListClientsByMechanicAsync(int mechanicId, CancellationToken cancellationToken)
    {
        return await db.Clients.AsNoTracking()
            .Where(client => db.Orders.Any(order => order.Mechanic.Id == mechanicId && order.Client.Id == client.Id))
            .OrderBy(client => client.FullName).ThenBy(client => client.Id)
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<RepeatClientCount>> ListRepeatClientsAsync(
        DateTime start, DateTime end, CancellationToken cancellationToken)
    {
        var counts = db.Orders.AsNoTracking()
            .Where(order => order.ReceiptDate >= start && order.ReceiptDate <= end)
            .GroupBy(order => EF.Property<int>(order, "ClientId"))
            .Where(orders => orders.Count() > 1)
            .Select(orders => new { ClientId = orders.Key, Count = orders.Count() });

        return await counts.Join(db.Clients, count => count.ClientId, client => client.Id,
                (count, client) => new { client.Id, client.FullName, count.Count })
            .OrderBy(client => client.Id)
            .Select(client => new RepeatClientCount(client.Id, client.FullName, client.Count))
            .ToListAsync(cancellationToken);
    }

    public Task<decimal?> GetOrderCostAsync(int orderId, CancellationToken cancellationToken)
    {
        return db.Orders.AsNoTracking().Where(order => order.Id == orderId)
            .Select(order => (decimal?)order.WorkTypes.Sum(workType => workType.Cost))
            .SingleOrDefaultAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<FrequentWorkTypeCount>> ListTopWorkTypesAsync(int limit, CancellationToken cancellationToken)
    {
        var counts = db.Orders.AsNoTracking().SelectMany(order => order.WorkTypes)
            .GroupBy(workType => workType.Id)
            .Select(works => new { WorkTypeId = works.Key, Count = works.Count() });

        return await counts.Join(db.WorkTypes, count => count.WorkTypeId, workType => workType.Id,
                (count, workType) => new { WorkType = workType, count.Count })
            .OrderByDescending(work => work.Count).ThenBy(work => work.WorkType.Id).Take(limit)
            .Select(work => new FrequentWorkTypeCount(work.WorkType, work.Count))
            .ToListAsync(cancellationToken);
    }
}
