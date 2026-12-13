using AutoService.Contracts;
using AutoService.Domain;

namespace AutoService.Application;

internal sealed class CarService(ICarRepository cars, IClientRepository clients, IUnitOfWork unitOfWork)
    : CrudService<Car, CreateCarInput, UpdateCarInput, CarResponse>(cars, unitOfWork), ICarService
{
    public async Task<IReadOnlyList<CarResponse>> ListByClientAsync(int clientId, CancellationToken cancellationToken)
    {
        var result = await cars.ListByClientAsync(clientId, cancellationToken);

        return [.. result.Select(EntityMapping.ToResponse)];
    }

    protected override CarResponse ToResponse(Car car) => EntityMapping.ToResponse(car);

    protected override async ValueTask<Car> CreateEntityAsync(CreateCarInput input, CancellationToken cancellationToken)
    {
        if (await clients.FindAsync(input.ClientId, cancellationToken) is null)
        {
            throw InputValidation.Invalid(nameof(input.ClientId), "Client does not exist.");
        }

        return new()
        {
            Id = 0,
            ClientId = input.ClientId,
            GovNumber = input.GovNumber.Trim().ToUpperInvariant(),
            Brand = input.Brand.Trim(),
            Model = input.Model.Trim(),
            Year = input.Year
        };
    }

    protected override ValueTask UpdateEntityAsync(Car car, UpdateCarInput input, CancellationToken cancellationToken)
    {
        car.GovNumber = input.GovNumber.Trim().ToUpperInvariant();
        car.Brand = input.Brand.Trim();
        car.Model = input.Model.Trim();
        car.Year = input.Year;

        return ValueTask.CompletedTask;
    }
}
