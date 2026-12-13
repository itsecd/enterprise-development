using AutoService.Application;
using AutoService.Contracts;
using Microsoft.AspNetCore.Mvc;

namespace AutoService.Api;

/// <summary>REST API для заказов.</summary>
/// <param name="service">Сервис приложения.</param>
[Route("api/orders")]
public sealed class OrdersController(IOrderService service)
    : CrudController<OrderInput, OrderInput, OrderResponse>(service, response => response.Id)
{
    /// <summary>Возвращает список записей.</summary>
    [HttpGet]
    public Task<IReadOnlyList<OrderResponse>> List(CancellationToken cancellationToken)
    {
        return service.ListAsync(cancellationToken);
    }
}
