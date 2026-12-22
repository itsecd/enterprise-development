using Microsoft.AspNetCore.Mvc;
using TransportCompany.Application.Contracts.VehicleModels;
using TransportCompany.Application.Services;

namespace TransportCompany.Server.Controllers;

/// <summary>
/// Контроллер для управления справочником моделей транспортных средств
/// </summary>
[ApiController]
[Route("api/[controller]")]
[ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
public class VehicleModelsController(
    ICrudService<VehicleModelRequest, VehicleModelResponse> vehicleModelService,
    ILogger<VehicleModelsController> logger)
    : BaseCrudController<VehicleModelRequest, VehicleModelResponse>(vehicleModelService, logger);