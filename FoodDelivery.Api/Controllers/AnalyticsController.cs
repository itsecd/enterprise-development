using FoodDelivery.Application.Contracts.Analytics;
using Microsoft.AspNetCore.Mvc;

namespace FoodDelivery.Api.Controllers;

/// <summary>
/// Контроллер аналитических запросов службы доставки.
/// </summary>
/// <param name="analyticsService">Сервис аналитики.</param>
[ApiController]
[Route("api/[controller]")]
public sealed class AnalyticsController(IAnalyticsService analyticsService) : ControllerBase
{
    /// <summary>
    /// Топ-5 ресторанов по количеству заказов.
    /// </summary>
    /// <param name="ct">Токен отмены операции.</param>
    [HttpGet("top-restaurants")]
    [EndpointSummary("Топ-5 ресторанов по количеству заказов")]
    [EndpointDescription("Возвращает идентификаторы до 5 ресторанов, отсортированных по убыванию числа заказов.")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<int>>> GetTop5Restaurants(CancellationToken ct)
    {
        var result = await analyticsService.GetTop5RestaurantsAsync(ct);
        return Ok(result);
    }

    /// <summary>
    /// Идентификаторы заказов с минимальным временем доставки.
    /// </summary>
    /// <param name="ct">Токен отмены операции.</param>
    [HttpGet("fastest-orders")]
    [EndpointSummary("Заказы с минимальным временем доставки")]
    [EndpointDescription("Возвращает идентификаторы доставленных заказов с наименьшей длительностью доставки.")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<int>>> GetFastestOrders(CancellationToken ct)
    {
        var result = await analyticsService.GetFastestOrdersAsync(ct);
        return Ok(result);
    }

    /// <summary>
    /// Идентификаторы клиентов, заказывавших в указанном ресторане, отсортированные по ФИО.
    /// </summary>
    /// <param name="restaurantId">Идентификатор ресторана.</param>
    /// <param name="ct">Токен отмены операции.</param>
    [HttpGet("restaurant-customers/{restaurantId:int}")]
    [EndpointSummary("Клиенты ресторана, отсортированные по ФИО")]
    [EndpointDescription("Возвращает уникальные идентификаторы клиентов, оформлявших заказы в указанном ресторане, упорядоченные по ФИО.")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<IReadOnlyList<int>>> GetCustomersByRestaurant(int restaurantId, CancellationToken ct)
    {
        var result = await analyticsService.GetCustomersByRestaurantAsync(restaurantId, ct);
        return Ok(result);
    }

    /// <summary>
    /// Сводная информация по категории блюд за указанный период времени.
    /// </summary>
    /// <param name="categoryId">Идентификатор категории блюд.</param>
    /// <param name="periodStart">Начало периода.</param>
    /// <param name="periodEnd">Окончание периода.</param>
    /// <param name="ct">Токен отмены операции.</param>
    [HttpGet("category-summary")]
    [EndpointSummary("Сводка по категории блюд за период")]
    [EndpointDescription("Возвращает количество заказов, общую сумму и средний чек по указанной категории блюд за заданный интервал дат.")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<CategorySummaryDto>> GetCategorySummary(
        [FromQuery] int categoryId,
        [FromQuery] DateTime periodStart,
        [FromQuery] DateTime periodEnd,
        CancellationToken ct)
    {
        var result = await analyticsService.GetCategorySummaryAsync(categoryId, periodStart, periodEnd, ct);
        return Ok(result);
    }

    /// <summary>
    /// Клиент, потративший наибольшую сумму за всё время.
    /// </summary>
    /// <param name="ct">Токен отмены операции.</param>
    [HttpGet("top-spending-customer")]
    [EndpointSummary("Клиент с наибольшей суммой заказов")]
    [EndpointDescription("Возвращает данные клиента, потратившего наибольшую сумму за всё время.")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<TopCustomerDto>> GetTopSpendingCustomer(CancellationToken ct)
    {
        var result = await analyticsService.GetTopSpendingCustomerAsync(ct);
        return Ok(result);
    }
}
