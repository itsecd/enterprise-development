using AutoService.Persistence;
using Microsoft.EntityFrameworkCore;

namespace AutoService.Api;

internal static class ReportEndpoints
{
    public static void Map(RouteGroupBuilder api)
    {
        var routes = api.MapGroup("/reports").WithTags("Reports");
        routes.MapGet("/work-types/{id:int}/mechanics", GetMechanicsAsync)
            .Produces<List<MechanicResponse>>().Produces(StatusCodes.Status404NotFound);
        routes.MapGet("/mechanics/{id:int}/clients", GetClientsAsync)
            .Produces<List<ClientResponse>>().Produces(StatusCodes.Status404NotFound);
        routes.MapGet("/repeat-clients", GetRepeatClientsAsync)
            .Produces<List<RepeatClientResponse>>().ProducesValidationProblem();
        routes.MapGet("/orders/{id:int}/cost", GetOrderCostAsync)
            .Produces<OrderCostResponse>().Produces(StatusCodes.Status404NotFound);
        routes.MapGet("/work-types/top", GetTopWorkTypesAsync);
    }

    private static async Task<IResult> GetMechanicsAsync(int id, AutoServiceDbContext db, CancellationToken ct)
    {
        var workType = await db.WorkTypes.AsNoTracking().SingleOrDefaultAsync(entity => entity.Id == id, ct);
        if (workType is null)
        {
            return Results.NotFound();
        }

        var mechanics = await db.Mechanics.AsNoTracking().Where(mechanic => mechanic.Specialization == workType.Category)
            .OrderBy(mechanic => mechanic.Id)
            .Select(mechanic => new MechanicResponse(
                mechanic.Id, mechanic.PassportNumber, mechanic.FullName, mechanic.Specialization, mechanic.Experience))
            .ToListAsync(ct);

        return Results.Ok(mechanics);
    }

    private static async Task<IResult> GetClientsAsync(int id, AutoServiceDbContext db, CancellationToken ct)
    {
        if (!await db.Mechanics.AnyAsync(mechanic => mechanic.Id == id, ct))
        {
            return Results.NotFound();
        }

        var clients = await db.Clients.AsNoTracking()
            .Where(client => db.Orders.Any(order => order.Mechanic.Id == id && order.Client.Id == client.Id))
            .OrderBy(client => client.FullName).ThenBy(client => client.Id)
            .Select(client => new ClientResponse(client.Id, client.FullName, client.Phone))
            .ToListAsync(ct);

        return Results.Ok(clients);
    }

    private static async Task<IResult> GetRepeatClientsAsync(DateTimeOffset? referenceDate, AutoServiceDbContext db, CancellationToken ct)
    {
        var end = (referenceDate ?? DateTimeOffset.UtcNow).UtcDateTime;
        if (end < DateTime.MinValue.AddMonths(1))
        {
            return DatabaseWrites.Invalid(nameof(referenceDate), "The reference date must allow a one-month lookback.");
        }

        var start = end.AddMonths(-1);
        var counts = db.Orders.AsNoTracking()
            .Where(order => order.ReceiptDate >= start && order.ReceiptDate <= end)
            .GroupBy(order => order.Client.Id)
            .Select(orders => new { ClientId = orders.Key, Count = orders.Count() })
            .Where(orders => orders.Count > 1);

        var repeats = await counts.Join(db.Clients, count => count.ClientId, client => client.Id,
                (count, client) => new { client.Id, client.FullName, count.Count })
            .OrderBy(client => client.Id)
            .Select(client => new RepeatClientResponse(client.Id, client.FullName, client.Count))
            .ToListAsync(ct);

        return Results.Ok(repeats);
    }

    private static async Task<IResult> GetOrderCostAsync(int id, AutoServiceDbContext db, CancellationToken ct)
    {
        var orderCost = await db.Orders.AsNoTracking().Where(order => order.Id == id)
            .Select(order => new OrderCostResponse(order.Id, order.WorkTypes.Sum(workType => workType.Cost)))
            .SingleOrDefaultAsync(ct);

        return orderCost is null ? Results.NotFound() : Results.Ok(orderCost);
    }

    private static async Task<List<FrequentWorkTypeResponse>> GetTopWorkTypesAsync(AutoServiceDbContext db, CancellationToken ct)
    {
        var counts = db.Orders.AsNoTracking().SelectMany(order => order.WorkTypes)
            .GroupBy(workType => workType.Id)
            .Select(works => new { WorkTypeId = works.Key, Count = works.Count() });

        return await counts.Join(db.WorkTypes, count => count.WorkTypeId, workType => workType.Id,
                (count, workType) => new { WorkType = workType, count.Count })
            .OrderByDescending(work => work.Count).ThenBy(work => work.WorkType.Id).Take(5)
            .Select(work => new FrequentWorkTypeResponse(work.WorkType.Id, work.WorkType.Name, work.WorkType.Category,
                work.WorkType.Cost, (int)work.WorkType.Duration.TotalMinutes, work.Count))
            .ToListAsync(ct);
    }
}
