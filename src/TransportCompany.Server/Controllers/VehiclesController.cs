using Microsoft.AspNetCore.Mvc;
using TransportCompany.Application.Contracts.Vehicles;
using TransportCompany.Application.Services;

namespace TransportCompany.Server.Controllers;

/// <summary>
/// Контроллер для управления парком транспортных средств
/// </summary>
[ApiController]
[Route("api/[controller]")]
[ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
[ProducesResponseType<ProblemDetails>(StatusCodes.Status422UnprocessableEntity)]
public class VehiclesController(
    ICrudService<VehicleRequest, VehicleResponse> vehicleService,
    ILogger<VehiclesController> logger)
    : BaseCrudController<VehicleRequest, VehicleResponse>(vehicleService, logger);