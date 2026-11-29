using Microsoft.AspNetCore.Mvc;
using TransportCompany.Application.Contracts.Analytics;
using TransportCompany.Application.Contracts.Clients;
using TransportCompany.Application.Contracts.Vehicles;
using TransportCompany.Application.Services;

namespace TransportCompany.Server.Controllers;

/// <summary>
/// Контроллер для выполнения аналитических запросов по данным транспортной компании
/// </summary>
[ApiController]
[Route("api/[controller]")]
[ProducesResponseType<ProblemDetails>(StatusCodes.Status500InternalServerError)]
public class AnalyticsController(
    AnalyticsService analyticsService,
    ILogger<AnalyticsController> logger) : ControllerBase
{
    /// <summary>
    /// 1. Возвращает клиентов, заказывавших перевозку на транспорте указанной модели
    /// </summary>
    /// <param name="vehicleModelId">Идентификатор модели транспортного средства</param>
    [HttpGet("clients-by-model/{vehicleModelId:int}")]
    [ProducesResponseType<IReadOnlyList<ClientResponse>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    public ActionResult<IReadOnlyList<ClientResponse>> GetClientsByVehicleModel(int vehicleModelId)
    {
        if (vehicleModelId <= 0)
        {
            logger.LogWarning("Получен некорректный идентификатор модели ТС: {VehicleModelId}", vehicleModelId);

            return Problem(
                detail: "Идентификатор модели транспортного средства должен быть положительным числом.",
                statusCode: StatusCodes.Status400BadRequest);
        }

        logger.LogInformation("Получен запрос клиентов по модели ТС с ID {VehicleModelId}", vehicleModelId);

        return Ok(analyticsService.GetClientsByVehicleModel(vehicleModelId));
    }

    /// <summary>
    /// 2. Возвращает транспортные средства, находящиеся в рейсе
    /// </summary>
    [HttpGet("vehicles-on-trip")]
    [ProducesResponseType<IReadOnlyList<VehicleResponse>>(StatusCodes.Status200OK)]
    public ActionResult<IReadOnlyList<VehicleResponse>> GetVehiclesOnTrip()
    {
        logger.LogInformation("Получен запрос транспортных средств, находящихся в рейсе");

        return Ok(analyticsService.GetVehiclesOnTrip());
    }

    /// <summary>
    /// 3. Возвращает топ-5 водителей по количеству рейсов
    /// </summary>
    [HttpGet("top-drivers")]
    [ProducesResponseType<IReadOnlyList<DriverTripCountResponse>>(StatusCodes.Status200OK)]
    public ActionResult<IReadOnlyList<DriverTripCountResponse>> GetTop5DriversByTripCount()
    {
        logger.LogInformation("Получен запрос топ-5 водителей по количеству рейсов");

        return Ok(analyticsService.GetTop5DriversByTripCount());
    }

    /// <summary>
    /// 4. Возвращает количество рейсов для каждого транспортного средства
    /// </summary>
    [HttpGet("trip-count-by-vehicle")]
    [ProducesResponseType<IReadOnlyList<VehicleTripCountResponse>>(StatusCodes.Status200OK)]
    public ActionResult<IReadOnlyList<VehicleTripCountResponse>> GetTripCountForEachVehicle()
    {
        logger.LogInformation("Получен запрос количества рейсов по каждому транспортному средству");

        return Ok(analyticsService.GetTripCountForEachVehicle());
    }

    /// <summary>
    /// 5. Возвращает топ-5 клиентов по сумме затрат на перевозки
    /// </summary>
    [HttpGet("top-clients-by-cost")]
    [ProducesResponseType<IReadOnlyList<ClientTotalCostResponse>>(StatusCodes.Status200OK)]
    public ActionResult<IReadOnlyList<ClientTotalCostResponse>> GetTop5ClientsByTotalCost()
    {
        logger.LogInformation("Получен запрос топ-5 клиентов по сумме затрат на перевозки");

        return Ok(analyticsService.GetTop5ClientsByTotalCost());
    }
}