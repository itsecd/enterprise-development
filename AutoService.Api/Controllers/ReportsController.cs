using AutoService.Application;
using AutoService.Contracts;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace AutoService.Api.Controllers;

/// <summary>REST API аналитических отчётов.</summary>
/// <param name="service">Сервис аналитики.</param>
[ApiController]
[Route("api/reports")]
public sealed class ReportsController(IAnalyticsService service) : ControllerBase
{
    /// <summary>Возвращает механиков по виду работ.</summary>
    /// <param name="id">Идентификатор вида работ.</param>
    /// <param name="cancellationToken">Токен отмены HTTP-запроса.</param>
    [HttpGet("work-types/{id:int}/mechanics")]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public Task<IReadOnlyList<MechanicResponse>> MechanicsByWorkType(int id, CancellationToken cancellationToken)
    {
        return service.GetMechanicsByWorkTypeAsync(id, cancellationToken);
    }

    /// <summary>Возвращает уникальных клиентов механика в порядке ФИО.</summary>
    /// <param name="id">Идентификатор механика.</param>
    /// <param name="cancellationToken">Токен отмены HTTP-запроса.</param>
    [HttpGet("mechanics/{id:int}/clients")]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public Task<IReadOnlyList<ClientResponse>> ClientsByMechanic(int id, CancellationToken cancellationToken)
    {
        return service.GetClientsByMechanicAsync(id, cancellationToken);
    }

    /// <summary>Возвращает число повторных обращений клиентов за месяц.</summary>
    /// <param name="referenceDate">Конец отчётного периода. По умолчанию используется текущее время UTC.</param>
    /// <param name="cancellationToken">Токен отмены HTTP-запроса.</param>
    [HttpGet("repeat-clients")]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    public Task<IReadOnlyList<RepeatClientResponse>> RepeatClients([FromQuery] DateTimeOffset? referenceDate,
        CancellationToken cancellationToken)
    {
        return service.GetRepeatClientsAsync(referenceDate, cancellationToken);
    }

    /// <summary>Возвращает стоимость работ для заказа.</summary>
    /// <param name="id">Идентификатор заказа.</param>
    /// <param name="cancellationToken">Токен отмены HTTP-запроса.</param>
    [HttpGet("orders/{id:int}/cost")]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public Task<OrderCostResponse> OrderCost(int id, CancellationToken cancellationToken)
    {
        return service.GetOrderCostAsync(id, cancellationToken);
    }

    /// <summary>Возвращает пять наиболее частых видов работ.</summary>
    [HttpGet("work-types/top")]
    public Task<IReadOnlyList<FrequentWorkTypeResponse>> TopWorkTypes(CancellationToken cancellationToken)
    {
        return service.GetTopWorkTypesAsync(cancellationToken);
    }
}
