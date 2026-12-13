using AutoService.Application;
using AutoService.Contracts;
using Microsoft.AspNetCore.Mvc;

namespace AutoService.Api;

/// <summary>REST API для автомобилей.</summary>
/// <param name="service">Сервис приложения.</param>
[Route("api/cars")]
public sealed class CarsController(ICarService service)
    : CrudController<CreateCarInput, UpdateCarInput, CarResponse>(service, response => response.Id)
{
    /// <summary>Возвращает список записей.</summary>
    [HttpGet]
    public Task<IReadOnlyList<CarResponse>> List([FromQuery] int? clientId, CancellationToken cancellationToken)
    {
        return clientId is { } id
            ? service.ListByClientAsync(id, cancellationToken)
            : service.ListAsync(cancellationToken);
    }
}
