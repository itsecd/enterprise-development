using Microsoft.AspNetCore.Mvc;
using TransportCompany.Application.Contracts.Clients;
using TransportCompany.Application.Services;

namespace TransportCompany.Server.Controllers;

/// <summary>
/// Контроллер для управления клиентами транспортной компании
/// </summary>
[ApiController]
[Route("api/[controller]")]
[ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
public class ClientsController(
    ICrudService<ClientRequest, ClientResponse> clientService,
    ILogger<ClientsController> logger)
    : BaseCrudController<ClientRequest, ClientResponse>(clientService, logger);