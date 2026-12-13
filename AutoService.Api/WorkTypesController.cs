using AutoService.Application;
using AutoService.Contracts;
using Microsoft.AspNetCore.Mvc;

namespace AutoService.Api;

/// <summary>REST API для видов работ.</summary>
/// <param name="service">Сервис приложения.</param>
[Route("api/work-types")]
public sealed class WorkTypesController(IWorkTypeService service)
    : CrudController<WorkTypeInput, WorkTypeInput, WorkTypeResponse>(service, response => response.Id)
{
    /// <summary>Возвращает список записей.</summary>
    [HttpGet]
    public Task<IReadOnlyList<WorkTypeResponse>> List(CancellationToken cancellationToken)
    {
        return service.ListAsync(cancellationToken);
    }
}
