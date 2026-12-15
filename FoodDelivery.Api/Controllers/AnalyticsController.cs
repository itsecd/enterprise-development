using FoodDelivery.Application.Contracts.Analytics;
using FoodDelivery.Application.Contracts.Clients;
using FoodDelivery.Application.Contracts.Orders;
using Microsoft.AspNetCore.Mvc;

namespace FoodDelivery.Api.Controllers;

/// <summary>
/// Контроллер аналитических запросов службы доставки еды.
/// </summary>
/// <param name="analyticsService">Сервис аналитических запросов.</param>
/// <param name="logger">Логгер контроллера аналитики.</param>
[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class AnalyticsController(
    IAnalyticsService analyticsService,
    ILogger<AnalyticsController> logger) : ControllerBase
{
    /// <summary>
    /// Возвращает топ-5 ресторанов по количеству оформленных заказов.
    /// </summary>
    /// <returns>Список топ-5 ресторанов с числом заказов.</returns>
    [HttpGet("top-restaurants")]
    [EndpointSummary("Топ-5 ресторанов по количеству заказов")]
    [EndpointDescription("Возвращает не более 5 ресторанов, отсортированных по убыванию числа заказов.")]
    [ProducesResponseType<IReadOnlyList<TopRestaurantDto>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<TopRestaurantDto>>> GetTop5RestaurantsByOrderCount()
    {
        logger.LogInformation("Запрос аналитики: топ-5 ресторанов по количеству заказов.");
        var result = await analyticsService.GetTop5RestaurantsByOrderCountAsync();
        logger.LogInformation("Возвращено ресторанов в топе: {Count}.", result.Count);
        return Ok(result);
    }

    /// <summary>
    /// Возвращает список заказов с минимальным временем доставки.
    /// </summary>
    /// <returns>Коллекция заказов с минимальной длительностью доставки.</returns>
    [HttpGet("fastest-orders")]
    [EndpointSummary("Заказы с минимальным временем доставки")]
    [EndpointDescription("Возвращает все доставленные заказы с наименьшей длительностью доставки.")]
    [ProducesResponseType<IReadOnlyList<OrderDto>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<OrderDto>>> GetOrdersWithMinimumDeliveryTime()
    {
        logger.LogInformation("Запрос аналитики: заказы с минимальным временем доставки.");
        var result = await analyticsService.GetOrdersWithMinimumDeliveryTimeAsync();
        logger.LogInformation("Найдено самых быстрых заказов: {Count}.", result.Count);
        return Ok(result);
    }

    /// <summary>
    /// Возвращает сведения обо всех клиентах, заказывавших в выбранном ресторане, упорядоченные по ФИО.
    /// </summary>
    /// <param name="restaurantId">Идентификатор ресторана.</param>
    /// <returns>Упорядоченный список клиентов выбранного ресторана.</returns>
    [HttpGet("restaurants/{restaurantId:int}/clients")]
    [EndpointSummary("Клиенты выбранного ресторана")]
    [EndpointDescription("Возвращает уникальных клиентов, оформлявших заказы в указанном ресторане, в алфавитном порядке по ФИО.")]
    [ProducesResponseType<IReadOnlyList<ClientDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<IReadOnlyList<ClientDto>>> GetClientsByRestaurant(int restaurantId)
    {
        logger.LogInformation("Запрос аналитики: клиенты ресторана с ID {RestaurantId}.", restaurantId);
        var result = await analyticsService.GetClientsByRestaurantAsync(restaurantId);
        logger.LogInformation("Найдено клиентов ресторана {RestaurantId}: {Count}.", restaurantId, result.Count);
        return Ok(result);
    }

    /// <summary>
    /// Возвращает сводную информацию о заказах по каждой категории блюд за указанный период.
    /// </summary>
    /// <param name="startDate">Начало периода (включительно).</param>
    /// <param name="endDate">Конец периода (включительно).</param>
    /// <returns>Сводная статистика по категориям блюд за период.</returns>
    [HttpGet("category-summary")]
    [EndpointSummary("Сводка по категориям за период")]
    [EndpointDescription("Возвращает количество уникальных заказов, общую и среднюю сумму по каждой категории блюд за период.")]
    [ProducesResponseType<IReadOnlyList<CategorySummaryDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<IReadOnlyList<CategorySummaryDto>>> GetCategorySummaryForPeriod(
        [FromQuery] DateTime startDate,
        [FromQuery] DateTime endDate)
    {
        logger.LogInformation(
            "Запрос аналитики: сводка по категориям за период с {StartDate} по {EndDate}.",
            startDate,
            endDate);
        var result = await analyticsService.GetCategorySummaryForPeriodAsync(startDate, endDate);
        logger.LogInformation("Сформирована сводка по категориям: {Count} записей.", result.Count);
        return Ok(result);
    }

    /// <summary>
    /// Возвращает информацию о клиентах, потративших наибольшую сумму за всё время работы.
    /// </summary>
    /// <returns>Список клиентов с максимальной суммой заказов.</returns>
    [HttpGet("top-spending-clients")]
    [EndpointSummary("Клиенты с наибольшей суммой заказов")]
    [EndpointDescription("Возвращает клиентов, потративших максимальную суммарную стоимость за всё время работы сервиса.")]
    [ProducesResponseType<IReadOnlyList<TopSpendingClientDto>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<TopSpendingClientDto>>> GetClientsWithHighestTotalSpend()
    {
        logger.LogInformation("Запрос аналитики: клиенты с наибольшей общей суммой заказов.");
        var result = await analyticsService.GetClientsWithHighestTotalSpendAsync();
        logger.LogInformation("Найдено клиентов с максимальными тратами: {Count}.", result.Count);
        return Ok(result);
    }
}
