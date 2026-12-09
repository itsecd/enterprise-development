using System.Linq.Expressions;
using AutoService.Domain;
using AutoService.Persistence;
using Microsoft.EntityFrameworkCore;

namespace AutoService.Api;

internal static class CarEndpoints
{
    private static readonly Expression<Func<Car, CarResponse>> _projection =
        car => new(car.Id, car.ClientId, car.GovNumber, car.Brand, car.Model, car.Year);

    public static void Map(RouteGroupBuilder api)
    {
        var routes = api.MapGroup("/cars").WithTags("Cars");
        routes.MapGet("", ListAsync);
        routes.MapGet("/{id:int}", GetAsync).Produces<CarResponse>().Produces(StatusCodes.Status404NotFound);
        routes.MapPost("", CreateAsync).ValidateBody<CreateCarInput>().Produces<CarResponse>(StatusCodes.Status201Created)
            .ProducesValidationProblem().Produces(StatusCodes.Status409Conflict);
        routes.MapPut("/{id:int}", UpdateAsync).ValidateBody<UpdateCarInput>().Produces(StatusCodes.Status204NoContent)
            .ProducesValidationProblem().Produces(StatusCodes.Status404NotFound).Produces(StatusCodes.Status409Conflict);
        routes.MapDelete("/{id:int}", DeleteAsync).Produces(StatusCodes.Status204NoContent)
            .Produces(StatusCodes.Status404NotFound).Produces(StatusCodes.Status409Conflict);
    }

    private static async Task<List<CarResponse>> ListAsync(int? clientId, AutoServiceDbContext db, CancellationToken ct)
    {
        var cars = db.Cars.AsNoTracking();
        if (clientId.HasValue)
        {
            cars = cars.Where(car => car.ClientId == clientId);
        }

        return await cars.OrderBy(car => car.Id).Select(_projection).ToListAsync(ct);
    }

    private static async Task<IResult> GetAsync(int id, AutoServiceDbContext db, CancellationToken ct)
    {
        var result = await db.Cars.AsNoTracking().Where(car => car.Id == id).Select(_projection).SingleOrDefaultAsync(ct);

        return result is null ? Results.NotFound() : Results.Ok(result);
    }

    private static async Task<IResult> CreateAsync(CreateCarInput input, AutoServiceDbContext db, CancellationToken ct)
    {
        if (!await db.Clients.AnyAsync(client => client.Id == input.ClientId, ct))
        {
            return DatabaseWrites.Invalid(nameof(input.ClientId), "Client does not exist.");
        }

        var car = new Car
        {
            Id = 0,
            ClientId = input.ClientId,
            GovNumber = input.GovNumber.Trim().ToUpperInvariant(),
            Brand = input.Brand.Trim(),
            Model = input.Model.Trim(),
            Year = input.Year
        };

        db.Cars.Add(car);

        return await DatabaseWrites.SaveAsync(db, () => Results.Created($"/api/cars/{car.Id}",
            new CarResponse(car.Id, car.ClientId, car.GovNumber, car.Brand, car.Model, car.Year)), ct);
    }

    private static async Task<IResult> UpdateAsync(int id, UpdateCarInput input, AutoServiceDbContext db, CancellationToken ct)
    {
        var car = await db.Cars.FindAsync([id], ct);
        if (car is null)
        {
            return Results.NotFound();
        }

        car.GovNumber = input.GovNumber.Trim().ToUpperInvariant();
        car.Brand = input.Brand.Trim();
        car.Model = input.Model.Trim();
        car.Year = input.Year;

        return await DatabaseWrites.SaveAsync(db, Results.NoContent, ct);
    }

    private static async Task<IResult> DeleteAsync(int id, AutoServiceDbContext db, CancellationToken ct)
    {
        var car = await db.Cars.FindAsync([id], ct);
        if (car is null)
        {
            return Results.NotFound();
        }

        db.Cars.Remove(car);

        return await DatabaseWrites.SaveAsync(db, Results.NoContent, ct);
    }
}
