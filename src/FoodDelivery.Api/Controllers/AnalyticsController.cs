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
public class AnalyticsController(AnalyticsService service) : ControllerBase
{
    /// <summary>
    /// Пять ресторанов с наибольшим количеством заказов.
    /// </summary>
    [HttpGet("top-restaurants")]
    public ActionResult<IReadOnlyList<RestaurantOrderCountDto>> GetTopRestaurants() => Ok(service.GetTopRestaurants());

    /// <summary>
    /// Заказы с минимальным временем доставки.
    /// </summary>
    [HttpGet("fastest-orders")]
    public ActionResult<IReadOnlyList<OrderDto>> GetFastestOrders() => Ok(service.GetFastestOrders());

    /// <summary>
    /// Возвращает клиентов ресторана с идентификатором <paramref name="id"/>.
    /// </summary>
    /// <param name="id">Идентификатор ресторана.</param>
    [HttpGet("restaurants/{id:int}/clients")]
    public ActionResult<IReadOnlyList<ClientDto>> GetRestaurantClients(int id) => Ok(service.GetRestaurantClients(id));

    /// <summary>
    /// Возвращает статистику по категориям за период от <paramref name="start"/> до <paramref name="end"/>.
    /// </summary>
    /// <param name="start">Начало периода включительно.</param>
    /// <param name="end">Конец периода исключительно.</param>
    [HttpGet("category-statistics")]
    public ActionResult<IReadOnlyList<CategoryStatisticsDto>> GetCategoryStatistics(DateTimeOffset start, DateTimeOffset end)
        => Ok(service.GetCategoryStatistics(start, end));

    /// <summary>
    /// Клиенты с максимальной суммой заказов.
    /// </summary>
    [HttpGet("top-clients")]
    public ActionResult<IReadOnlyList<ClientSpendingDto>> GetTopClients() => Ok(service.GetTopClients());
}
