using EnterpriseDevelopment.Application.Interfaces;
using EnterpriseDevelopment.Contracts.DTOs.Analytics;
using Microsoft.AspNetCore.Mvc;

namespace EnterpriseDevelopment.Api.Controllers;

/// <summary>
/// Контроллер аналитики службы доставки еды
/// </summary>
[ApiController]
[Route("analytics")]
public class AnalyticsController(
    IAnalyticsService service,
    ILogger<AnalyticsController> logger) : ControllerBase
{
    /// <summary>
    /// Получает пять ресторанов с наибольшим количеством заказов
    /// </summary>
    /// <returns>Список ресторанов с количеством заказов</returns>
    [HttpGet("top-restaurants")]
    public async Task<ActionResult<IEnumerable<TopRestaurantDto>>> GetTopRestaurants()
    {
        logger.LogInformation("Запрошена аналитика популярных ресторанов");

        var restaurants = await service.GetTopRestaurantsAsync(HttpContext.RequestAborted);

        return Ok(restaurants);
    }

    /// <summary>
    /// Получает заказы с минимальным временем доставки
    /// </summary>
    /// <returns>Список самых быстрых заказов</returns>
    [HttpGet("fastest-orders")]
    public async Task<ActionResult<IEnumerable<FastestOrderDto>>> GetFastestOrders()
    {
        logger.LogInformation("Запрошена аналитика времени доставки");

        var orders = await service.GetFastestOrdersAsync(HttpContext.RequestAborted);

        return Ok(orders);
    }

    /// <summary>
    /// Получает уникальных клиентов ресторана
    /// </summary>
    /// <param name="restaurantId">Идентификатор ресторана</param>
    /// <returns>Список клиентов ресторана</returns>
    [HttpGet("restaurants/{restaurantId:int}/clients")]
    public async Task<ActionResult<IEnumerable<RestaurantClientDto>>> GetRestaurantClients(
        int restaurantId)
    {
        logger.LogInformation(
            "Запрошены клиенты ресторана {RestaurantId}",
            restaurantId);

        var clients = await service.GetRestaurantClientsAsync(restaurantId, HttpContext.RequestAborted);

        return Ok(clients);
    }

    /// <summary>
    /// Получает статистику блюд по категориям за период
    /// </summary>
    /// <param name="startDate">Начальная дата периода</param>
    /// <param name="endDate">Конечная дата периода</param>
    /// <returns>Статистика категорий блюд</returns>
    [HttpGet("category-statistics")]
    public async Task<ActionResult<IEnumerable<CategoryStatisticsDto>>> GetCategoryStatistics(
        [FromQuery] DateTimeOffset startDate,
        [FromQuery] DateTimeOffset endDate)
    {
        logger.LogInformation(
            "Запрошена статистика категорий за период с {StartDate} по {EndDate}",
            startDate,
            endDate);

        var statistics = await service.GetCategoryStatisticsAsync(
            startDate,
            endDate,
            HttpContext.RequestAborted);

        return Ok(statistics);
    }

    /// <summary>
    /// Получает клиентов с наибольшей суммой заказов
    /// </summary>
    /// <returns>Список клиентов с максимальной суммой заказов</returns>
    [HttpGet("top-clients")]
    public async Task<ActionResult<IEnumerable<TopClientDto>>> GetTopClients()
    {
        logger.LogInformation(
            "Запрошена аналитика наиболее активных клиентов");

        var clients = await service.GetTopClientsAsync(HttpContext.RequestAborted);

        return Ok(clients);
    }
}
