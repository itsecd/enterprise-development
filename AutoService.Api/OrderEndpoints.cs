using System.Linq.Expressions;
using AutoService.Domain;
using AutoService.Persistence;
using Microsoft.EntityFrameworkCore;

namespace AutoService.Api;

internal static class OrderEndpoints
{
    private static readonly Expression<Func<Order, OrderResponse>> _projection =
        order => new(order.Id, order.Car.Id, order.Client.Id, order.Mechanic.Id,
            order.WorkTypes.OrderBy(workType => workType.Id).Select(workType => workType.Id).ToArray(),
            new DateTimeOffset(DateTime.SpecifyKind(order.ReceiptDate, DateTimeKind.Utc)),
            order.IssueDate.HasValue ? new DateTimeOffset(DateTime.SpecifyKind(order.IssueDate.Value, DateTimeKind.Utc)) : null);

    public static void Map(RouteGroupBuilder api)
    {
        var routes = api.MapGroup("/orders").WithTags("Orders");
        routes.MapGet("", async (AutoServiceDbContext db, CancellationToken ct) =>
            await db.Orders.AsNoTracking().OrderBy(order => order.Id).Select(_projection).ToListAsync(ct));
        routes.MapGet("/{id:int}", GetAsync).Produces<OrderResponse>().Produces(StatusCodes.Status404NotFound);
        routes.MapPost("", (OrderInput input, AutoServiceDbContext db, CancellationToken ct) =>
            SaveAsync(null, input, db, ct)).ValidateBody<OrderInput>().Produces<OrderResponse>(StatusCodes.Status201Created)
            .ProducesValidationProblem().Produces(StatusCodes.Status409Conflict);
        routes.MapPut("/{id:int}", (int id, OrderInput input, AutoServiceDbContext db, CancellationToken ct) =>
            SaveAsync(id, input, db, ct)).ValidateBody<OrderInput>().Produces(StatusCodes.Status204NoContent)
            .ProducesValidationProblem().Produces(StatusCodes.Status404NotFound).Produces(StatusCodes.Status409Conflict);
        routes.MapDelete("/{id:int}", DeleteAsync).Produces(StatusCodes.Status204NoContent)
            .Produces(StatusCodes.Status404NotFound).Produces(StatusCodes.Status409Conflict);
    }

    private static async Task<IResult> GetAsync(int id, AutoServiceDbContext db, CancellationToken ct)
    {
        var result = await db.Orders.AsNoTracking().Where(order => order.Id == id).Select(_projection).SingleOrDefaultAsync(ct);

        return result is null ? Results.NotFound() : Results.Ok(result);
    }

    private static async Task<IResult> SaveAsync(int? id, OrderInput input, AutoServiceDbContext db, CancellationToken ct)
    {
        Order? order = null;
        if (id.HasValue)
        {
            order = await db.Orders.Include(entity => entity.WorkTypes).SingleOrDefaultAsync(entity => entity.Id == id, ct);
            if (order is null)
            {
                return Results.NotFound();
            }
        }

        if (input.ReceiptDate == default)
        {
            return DatabaseWrites.Invalid(nameof(input.ReceiptDate), "A receipt date is required.");
        }

        if (input.IssueDate < input.ReceiptDate)
        {
            return DatabaseWrites.Invalid(nameof(input.IssueDate), "The issue date must be on or after the receipt date.");
        }

        if (input.WorkTypeIds is not { Length: > 0 } || input.WorkTypeIds.Distinct().Count() != input.WorkTypeIds.Length)
        {
            return DatabaseWrites.Invalid(nameof(input.WorkTypeIds), "Enter at least one work type, without duplicates.");
        }

        var car = await db.Cars.FindAsync([input.CarId], ct);
        if (car is null || car.ClientId != input.ClientId)
        {
            return DatabaseWrites.Invalid(nameof(input.CarId), "The car must belong to the specified client.");
        }

        var client = await db.Clients.FindAsync([input.ClientId], ct);
        var mechanic = await db.Mechanics.FindAsync([input.MechanicId], ct);
        if (client is null || mechanic is null)
        {
            return DatabaseWrites.Invalid(nameof(input.MechanicId), "The client and mechanic must exist.");
        }

        var workTypes = await db.WorkTypes.Where(workType => input.WorkTypeIds.Contains(workType.Id)).ToListAsync(ct);
        if (workTypes.Count != input.WorkTypeIds.Length)
        {
            return DatabaseWrites.Invalid(nameof(input.WorkTypeIds), "All work types must exist.");
        }

        if (order is null)
        {
            order = new()
            {
                Id = 0,
                Car = car,
                Client = client,
                Mechanic = mechanic,
                WorkTypes = workTypes,
                ReceiptDate = input.ReceiptDate.UtcDateTime,
                IssueDate = input.IssueDate?.UtcDateTime
            };

            db.Orders.Add(order);

            return await DatabaseWrites.SaveAsync(db, () => Results.Created($"/api/orders/{order.Id}",
                new OrderResponse(order.Id, car.Id, client.Id, mechanic.Id, [.. input.WorkTypeIds.Order()],
                    input.ReceiptDate.ToUniversalTime(), input.IssueDate?.ToUniversalTime())), ct);
        }

        order.Car = car;
        order.Client = client;
        order.Mechanic = mechanic;
        order.WorkTypes = workTypes;
        order.ReceiptDate = input.ReceiptDate.UtcDateTime;
        order.IssueDate = input.IssueDate?.UtcDateTime;

        return await DatabaseWrites.SaveAsync(db, Results.NoContent, ct);
    }

    private static async Task<IResult> DeleteAsync(int id, AutoServiceDbContext db, CancellationToken ct)
    {
        var order = await db.Orders.FindAsync([id], ct);
        if (order is null)
        {
            return Results.NotFound();
        }

        db.Orders.Remove(order);

        return await DatabaseWrites.SaveAsync(db, Results.NoContent, ct);
    }
}
