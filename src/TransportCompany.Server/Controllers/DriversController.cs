using Microsoft.AspNetCore.Mvc;
using TransportCompany.Application.Contracts.Drivers;
using TransportCompany.Application.Services;

namespace TransportCompany.Server.Controllers;

/// <summary>
/// Контроллер для управления водителями
/// </summary>
[ApiController]
[Route("api/[controller]")]
[ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
public class DriversController(
    ICrudService<DriverRequest, DriverResponse> driverService,
    ILogger<DriversController> logger)
    : BaseCrudController<DriverRequest, DriverResponse>(driverService, logger);