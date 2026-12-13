using AutoService.Application;
using AutoService.Contracts;
using Microsoft.AspNetCore.Mvc;

namespace AutoService.Api;

/// <summary>REST API для клиентов.</summary>
/// <param name="service">Сервис приложения.</param>
[Route("api/clients")]
public sealed class ClientsController(IClientService service)
    : CrudController<ClientInput, ClientInput, ClientResponse>(service, response => response.Id)
{
    /// <summary>Возвращает список записей.</summary>
    [HttpGet]
    public Task<IReadOnlyList<ClientResponse>> List(CancellationToken cancellationToken)
    {
        return service.ListAsync(cancellationToken);
    }
}
