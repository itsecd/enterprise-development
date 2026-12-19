using FoodDelivery.Application;
using FoodDelivery.Contracts;
using Microsoft.AspNetCore.Mvc;

namespace FoodDelivery.Api.Controllers;

/// <summary>
/// Аналитические запросы.
/// </summary>
/// <param name="service">Сервис аналитических запросов.</param>
[ApiController]
[Route("api/analytics")]
public class AnalyticsController(IAnalyticsService service) : ControllerBase
{
    /// <summary>
    /// Пять ресторанов с наибольшим количеством заказов.
    /// </summary>
    /// <param name="cancellationToken">Токен отмены HTTP-запроса.</param>
    [HttpGet("top-restaurants")]
    public async Task<ActionResult<IReadOnlyList<RestaurantOrderCountDto>>> GetTopRestaurants(CancellationToken cancellationToken)
        => Ok(await service.GetTopRestaurantsAsync(cancellationToken));

    /// <summary>
    /// Заказы с минимальным временем доставки.
    /// </summary>
    /// <param name="cancellationToken">Токен отмены HTTP-запроса.</param>
    [HttpGet("fastest-orders")]
    public async Task<ActionResult<IReadOnlyList<OrderDto>>> GetFastestOrders(CancellationToken cancellationToken)
        => Ok(await service.GetFastestOrdersAsync(cancellationToken));

    /// <summary>
    /// Возвращает клиентов ресторана с идентификатором <paramref name="id"/>.
    /// </summary>
    /// <param name="id">Идентификатор ресторана.</param>
    /// <param name="cancellationToken">Токен отмены HTTP-запроса.</param>
    [HttpGet("restaurants/{id:int}/clients")]
    public async Task<ActionResult<IReadOnlyList<ClientDto>>> GetRestaurantClients(int id, CancellationToken cancellationToken)
        => Ok(await service.GetRestaurantClientsAsync(id, cancellationToken));

    /// <summary>
    /// Возвращает статистику по категориям за период от <paramref name="start"/> до <paramref name="end"/>.
    /// </summary>
    /// <param name="start">Начало периода включительно.</param>
    /// <param name="end">Конец периода исключительно.</param>
    /// <param name="cancellationToken">Токен отмены HTTP-запроса.</param>
    [HttpGet("category-statistics")]
    public async Task<ActionResult<IReadOnlyList<CategoryStatisticsDto>>> GetCategoryStatistics(DateTimeOffset start, DateTimeOffset end, CancellationToken cancellationToken)
        => Ok(await service.GetCategoryStatisticsAsync(start, end, cancellationToken));

    /// <summary>
    /// Клиенты с максимальной суммой заказов.
    /// </summary>
    /// <param name="cancellationToken">Токен отмены HTTP-запроса.</param>
    [HttpGet("top-clients")]
    public async Task<ActionResult<IReadOnlyList<ClientSpendingDto>>> GetTopClients(CancellationToken cancellationToken)
        => Ok(await service.GetTopClientsAsync(cancellationToken));
}
