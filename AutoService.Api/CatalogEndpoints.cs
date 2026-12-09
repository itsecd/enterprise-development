using System.Linq.Expressions;
using AutoService.Domain;
using AutoService.Persistence;
using Microsoft.EntityFrameworkCore;

namespace AutoService.Api;

internal static class CatalogEndpoints
{
    private static readonly Expression<Func<Client, ClientResponse>> _clientProjection =
        client => new(client.Id, client.FullName, client.Phone);

    private static readonly Expression<Func<Mechanic, MechanicResponse>> _mechanicProjection =
        mechanic => new(mechanic.Id, mechanic.PassportNumber, mechanic.FullName, mechanic.Specialization, mechanic.Experience);

    private static readonly Expression<Func<WorkType, WorkTypeResponse>> _workTypeProjection =
        workType => new(workType.Id, workType.Name, workType.Category, workType.Cost, (int)workType.Duration.TotalMinutes);

    public static void Map(RouteGroupBuilder api)
    {
        var clientResponse = _clientProjection.Compile();
        var clients = MapReadAndDelete(api, "/clients", "Clients", _clientProjection);
        clients.MapPost("", (ClientInput input, AutoServiceDbContext db, CancellationToken ct) =>
            CreateAsync(db, new Client { Id = 0, FullName = input.FullName.Trim(), Phone = input.Phone?.Trim() },
                clientResponse, "/api/clients", ct))
            .ValidateBody<ClientInput>()
            .Produces<ClientResponse>(StatusCodes.Status201Created).ProducesValidationProblem()
            .Produces(StatusCodes.Status409Conflict);
        clients.MapPut("/{id:int}", (int id, ClientInput input, AutoServiceDbContext db, CancellationToken ct) =>
            UpdateAsync<Client>(db, id, client =>
            {
                client.FullName = input.FullName.Trim();
                client.Phone = input.Phone?.Trim();
            }, ct)).ValidateBody<ClientInput>().Produces(StatusCodes.Status204NoContent).ProducesValidationProblem()
            .Produces(StatusCodes.Status404NotFound).Produces(StatusCodes.Status409Conflict);

        var mechanicResponse = _mechanicProjection.Compile();
        var mechanics = MapReadAndDelete(api, "/mechanics", "Mechanics", _mechanicProjection);
        mechanics.MapPost("", (MechanicInput input, AutoServiceDbContext db, CancellationToken ct) =>
            CreateAsync(db, new Mechanic
            {
                Id = 0,
                PassportNumber = input.PassportNumber.Trim(),
                FullName = input.FullName.Trim(),
                Specialization = input.Specialization,
                Experience = input.Experience
            }, mechanicResponse, "/api/mechanics", ct))
            .ValidateBody<MechanicInput>()
            .Produces<MechanicResponse>(StatusCodes.Status201Created).ProducesValidationProblem()
            .Produces(StatusCodes.Status409Conflict);
        mechanics.MapPut("/{id:int}", (int id, MechanicInput input, AutoServiceDbContext db, CancellationToken ct) =>
            UpdateAsync<Mechanic>(db, id, mechanic =>
            {
                mechanic.PassportNumber = input.PassportNumber.Trim();
                mechanic.FullName = input.FullName.Trim();
                mechanic.Specialization = input.Specialization;
                mechanic.Experience = input.Experience;
            }, ct)).ValidateBody<MechanicInput>().Produces(StatusCodes.Status204NoContent).ProducesValidationProblem()
            .Produces(StatusCodes.Status404NotFound).Produces(StatusCodes.Status409Conflict);

        var workTypeResponse = _workTypeProjection.Compile();
        var workTypes = MapReadAndDelete(api, "/work-types", "Work types", _workTypeProjection);
        workTypes.MapPost("", (WorkTypeInput input, AutoServiceDbContext db, CancellationToken ct) =>
            CreateAsync(db, new WorkType
            {
                Id = 0,
                Name = input.Name.Trim(),
                Category = input.Category,
                Cost = input.Cost,
                Duration = TimeSpan.FromMinutes(input.DurationMinutes)
            }, workTypeResponse, "/api/work-types", ct))
            .ValidateBody<WorkTypeInput>()
            .Produces<WorkTypeResponse>(StatusCodes.Status201Created).ProducesValidationProblem()
            .Produces(StatusCodes.Status409Conflict);
        workTypes.MapPut("/{id:int}", (int id, WorkTypeInput input, AutoServiceDbContext db, CancellationToken ct) =>
            UpdateAsync<WorkType>(db, id, workType =>
            {
                workType.Name = input.Name.Trim();
                workType.Category = input.Category;
                workType.Cost = input.Cost;
                workType.Duration = TimeSpan.FromMinutes(input.DurationMinutes);
            }, ct)).ValidateBody<WorkTypeInput>().Produces(StatusCodes.Status204NoContent).ProducesValidationProblem()
            .Produces(StatusCodes.Status404NotFound).Produces(StatusCodes.Status409Conflict);
    }

    private static RouteGroupBuilder MapReadAndDelete<TEntity, TResponse>(
        RouteGroupBuilder api, string path, string tag, Expression<Func<TEntity, TResponse>> projection)
        where TEntity : class
        where TResponse : class
    {
        var routes = api.MapGroup(path).WithTags(tag);
        routes.MapGet("", async (AutoServiceDbContext db, CancellationToken ct) =>
            await db.Set<TEntity>().AsNoTracking().OrderBy(entity => EF.Property<int>(entity, "Id"))
                .Select(projection).ToListAsync(ct));

        routes.MapGet("/{id:int}", async (int id, AutoServiceDbContext db, CancellationToken ct) =>
        {
            var result = await db.Set<TEntity>().AsNoTracking()
                .Where(entity => EF.Property<int>(entity, "Id") == id).Select(projection).SingleOrDefaultAsync(ct);

            return result is null ? Results.NotFound() : Results.Ok(result);
        }).Produces<TResponse>().Produces(StatusCodes.Status404NotFound);

        routes.MapDelete("/{id:int}", async (int id, AutoServiceDbContext db, CancellationToken ct) =>
        {
            var entity = await db.Set<TEntity>().FindAsync([id], ct);
            if (entity is null)
            {
                return Results.NotFound();
            }

            db.Remove(entity);

            return await DatabaseWrites.SaveAsync(db, Results.NoContent, ct);
        }).Produces(StatusCodes.Status204NoContent).Produces(StatusCodes.Status404NotFound).Produces(StatusCodes.Status409Conflict);

        return routes;
    }

    private static async Task<IResult> CreateAsync<TEntity, TResponse>(
        AutoServiceDbContext db, TEntity entity, Func<TEntity, TResponse> toResponse, string path, CancellationToken ct)
        where TEntity : class
    {
        var entry = db.Add(entity);

        return await DatabaseWrites.SaveAsync(db,
            () => Results.Created($"{path}/{entry.Property<int>("Id").CurrentValue}", toResponse(entity)), ct);
    }

    private static async Task<IResult> UpdateAsync<TEntity>(
        AutoServiceDbContext db, int id, Action<TEntity> update, CancellationToken ct)
        where TEntity : class
    {
        var entity = await db.Set<TEntity>().FindAsync([id], ct);
        if (entity is null)
        {
            return Results.NotFound();
        }

        update(entity);

        return await DatabaseWrites.SaveAsync(db, Results.NoContent, ct);
    }
}
