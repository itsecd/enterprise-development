using Microsoft.AspNetCore.Mvc;
using TransportCompany.Application.Contracts.Trips;
using TransportCompany.Application.Services;

namespace TransportCompany.Server.Controllers;

/// <summary>
/// Контроллер для управления рейсами
/// </summary>
[ApiController]
[Route("api/[controller]")]
[ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
[ProducesResponseType<ProblemDetails>(StatusCodes.Status422UnprocessableEntity)]
public class TripsController(
    ICrudService<TripRequest, TripResponse> tripService,
    ILogger<TripsController> logger)
    : BaseCrudController<TripRequest, TripResponse>(tripService, logger);