using AutoService.Application;
using AutoService.Contracts;
using Microsoft.AspNetCore.Mvc;

namespace AutoService.Api;

/// <summary>REST API для механиков.</summary>
/// <param name="service">Сервис приложения.</param>
[Route("api/mechanics")]
public sealed class MechanicsController(IMechanicService service)
    : CrudController<MechanicInput, MechanicInput, MechanicResponse>(service, response => response.Id)
{
    /// <summary>Возвращает список записей.</summary>
    [HttpGet]
    public Task<IReadOnlyList<MechanicResponse>> List(CancellationToken cancellationToken)
    {
        return service.ListAsync(cancellationToken);
    }
}
