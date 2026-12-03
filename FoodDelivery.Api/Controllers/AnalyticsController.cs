using FoodDelivery.Application.Contracts.Analytics;
using FoodDelivery.Application.Contracts.Clients;
using FoodDelivery.Application.Contracts.Orders;
using Microsoft.AspNetCore.Mvc;

namespace FoodDelivery.Api.Controllers;

/// <summary>
/// Контроллер аналитических запросов службы доставки еды.
/// </summary>
/// <param name="analyticsService">Сервис аналитических запросов.</param>
[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class AnalyticsController(IAnalyticsService analyticsService) : ControllerBase
{
    /// <summary>
    /// Возвращает топ-5 ресторанов по количеству оформленных заказов.
    /// </summary>
    /// <returns>Список топ-5 ресторанов с числом заказов.</returns>
    [HttpGet("top-restaurants")]
    [ProducesResponseType<IReadOnlyList<TopRestaurantDto>>(StatusCodes.Status200OK)]
    public ActionResult<IReadOnlyList<TopRestaurantDto>> GetTop5RestaurantsByOrderCount()
    {
        return Ok(analyticsService.GetTop5RestaurantsByOrderCount());
    }

    /// <summary>
    /// Возвращает список заказов с минимальным временем доставки.
    /// </summary>
    /// <returns>Коллекция заказов с минимальной длительностью доставки.</returns>
    [HttpGet("fastest-orders")]
    [ProducesResponseType<IReadOnlyList<OrderDto>>(StatusCodes.Status200OK)]
    public ActionResult<IReadOnlyList<OrderDto>> GetOrdersWithMinimumDeliveryTime()
    {
        return Ok(analyticsService.GetOrdersWithMinimumDeliveryTime());
    }

    /// <summary>
    /// Возвращает сведения обо всех клиентах, заказывавших в выбранном ресторане, упорядоченные по ФИО.
    /// </summary>
    /// <param name="restaurantId">Идентификатор ресторана.</param>
    /// <returns>Упорядоченный список клиентов выбранного ресторана.</returns>
    [HttpGet("restaurants/{restaurantId:int}/clients")]
    [ProducesResponseType<IReadOnlyList<ClientDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public ActionResult<IReadOnlyList<ClientDto>> GetClientsByRestaurant(int restaurantId)
    {
        return Ok(analyticsService.GetClientsByRestaurant(restaurantId));
    }

    /// <summary>
    /// Возвращает сводную информацию о заказах по каждой категории блюд за указанный период.
    /// </summary>
    /// <param name="startDate">Начало периода (включительно).</param>
    /// <param name="endDate">Конец периода (включительно).</param>
    /// <returns>Сводная статистика по категориям блюд за период.</returns>
    [HttpGet("category-summary")]
    [ProducesResponseType<IReadOnlyList<CategorySummaryDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    public ActionResult<IReadOnlyList<CategorySummaryDto>> GetCategorySummaryForPeriod(
        [FromQuery] DateTime startDate,
        [FromQuery] DateTime endDate)
    {
        return Ok(analyticsService.GetCategorySummaryForPeriod(startDate, endDate));
    }

    /// <summary>
    /// Возвращает информацию о клиентах, потративших наибольшую сумму за всё время работы.
    /// </summary>
    /// <returns>Список клиентов с максимальной суммой заказов.</returns>
    [HttpGet("top-spending-clients")]
    [ProducesResponseType<IReadOnlyList<TopSpendingClientDto>>(StatusCodes.Status200OK)]
    public ActionResult<IReadOnlyList<TopSpendingClientDto>> GetClientsWithHighestTotalSpend()
    {
        return Ok(analyticsService.GetClientsWithHighestTotalSpend());
    }
}
