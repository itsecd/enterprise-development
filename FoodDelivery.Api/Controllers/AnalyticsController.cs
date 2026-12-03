using FoodDelivery.Application.Contracts.Dto;
using FoodDelivery.Application.Contracts.Dto.Analytics;
using FoodDelivery.Application.Contracts.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace FoodDelivery.Api.Controllers;

/// <summary>
/// Контроллер для выполнения аналитических запросов по данным службы доставки еды
/// </summary>
[Route("api/[controller]")]
[ApiController]
public class AnalyticsController(
    IAnalyticsService service,
    ILogger<AnalyticsController> logger) : ControllerBase
{
    /// <summary>
    /// Получение топ ресторанов по количеству заказов
    /// </summary>
    [HttpGet("top-restaurants")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<IList<RestaurantOrderCountDto>>> GetTopRestaurantsByOrderCount([FromQuery] int count = 5)
    {
        logger.LogInformation("{Method} method of {Controller} is called with {Count} parameter", nameof(GetTopRestaurantsByOrderCount), GetType().Name, count);
        try
        {
            var res = await service.GetTopRestaurantsByOrderCount(count);
            logger.LogInformation("{Method} method of {Controller} executed successfully", nameof(GetTopRestaurantsByOrderCount), GetType().Name);
            return res.Count > 0 ? Ok(res) : NoContent();
        }
        catch (ArgumentException ex)
        {
            logger.LogWarning(ex, "Invalid argument in {Method} method of {Controller}", nameof(GetTopRestaurantsByOrderCount), GetType().Name);
            return BadRequest(ex.Message);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "An exception happened during {Method} method of {Controller}", nameof(GetTopRestaurantsByOrderCount), GetType().Name);
            return StatusCode(StatusCodes.Status500InternalServerError, $"{ex.Message}\n\r{ex.InnerException?.Message}");
        }
    }

    /// <summary>
    /// Получение списка заказов с минимальным временем доставки
    /// </summary>
    [HttpGet("orders/min-delivery-time")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<IList<OrderDeliveryTimeDto>>> GetOrdersWithMinDeliveryTime()
    {
        logger.LogInformation("{Method} method of {Controller} is called", nameof(GetOrdersWithMinDeliveryTime), GetType().Name);
        try
        {
            var res = await service.GetOrdersWithMinDeliveryTime();
            logger.LogInformation("{Method} method of {Controller} executed successfully", nameof(GetOrdersWithMinDeliveryTime), GetType().Name);
            return res.Count > 0 ? Ok(res) : NoContent();
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "An exception happened during {Method} method of {Controller}", nameof(GetOrdersWithMinDeliveryTime), GetType().Name);
            return StatusCode(StatusCodes.Status500InternalServerError, $"{ex.Message}\n\r{ex.InnerException?.Message}");
        }
    }

    /// <summary>
    /// Получение списка клиентов, заказывавших блюда в указанном ресторане, упорядоченного по ФИО
    /// </summary>
    [HttpGet("restaurants/{restaurantId:int}/customers")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<IList<CustomerDto>>> GetCustomersByRestaurantOrderedByFullName(int restaurantId)
    {
        logger.LogInformation("{Method} method of {Controller} is called with {RestaurantId} parameter", nameof(GetCustomersByRestaurantOrderedByFullName), GetType().Name, restaurantId);
        try
        {
            var res = await service.GetCustomersByRestaurantOrderedByFullName(restaurantId);
            logger.LogInformation("{Method} method of {Controller} executed successfully", nameof(GetCustomersByRestaurantOrderedByFullName), GetType().Name);
            return res.Count > 0 ? Ok(res) : NoContent();
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "An exception happened during {Method} method of {Controller}", nameof(GetCustomersByRestaurantOrderedByFullName), GetType().Name);
            return StatusCode(StatusCodes.Status500InternalServerError, $"{ex.Message}\n\r{ex.InnerException?.Message}");
        }
    }

    /// <summary>
    /// Получение сводной информации о заказах по каждой категории блюд за указанный период
    /// </summary>
    [HttpGet("categories/summary")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<IList<CategoryOrderSummaryDto>>> GetOrderSummaryByCategoryForPeriod(
        [FromQuery] DateTime periodStart,
        [FromQuery] DateTime periodEnd)
    {
        logger.LogInformation("{Method} method of {Controller} is called with {Start} - {End}", nameof(GetOrderSummaryByCategoryForPeriod), GetType().Name, periodStart, periodEnd);
        try
        {
            var res = await service.GetOrderSummaryByCategoryForPeriod(periodStart, periodEnd);
            logger.LogInformation("{Method} method of {Controller} executed successfully", nameof(GetOrderSummaryByCategoryForPeriod), GetType().Name);
            return res.Count > 0 ? Ok(res) : NoContent();
        }
        catch (ArgumentException ex)
        {
            logger.LogWarning(ex, "Invalid period in {Method} method of {Controller}", nameof(GetOrderSummaryByCategoryForPeriod), GetType().Name);
            return BadRequest(ex.Message);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "An exception happened during {Method} method of {Controller}", nameof(GetOrderSummaryByCategoryForPeriod), GetType().Name);
            return StatusCode(StatusCodes.Status500InternalServerError, $"{ex.Message}\n\r{ex.InnerException?.Message}");
        }
    }

    /// <summary>
    /// Получение информации о клиенте, который потратил на доставку наибольшую сумму за все время работы приложения
    /// </summary>
    [HttpGet("customers/max-spend")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<CustomerSpendSummaryDto>> GetCustomerWithMaxSpendOnDelivery()
    {
        logger.LogInformation("{Method} method of {Controller} is called", nameof(GetCustomerWithMaxSpendOnDelivery), GetType().Name);
        try
        {
            var res = await service.GetCustomerWithMaxSpendOnDelivery();
            logger.LogInformation("{Method} method of {Controller} executed successfully", nameof(GetCustomerWithMaxSpendOnDelivery), GetType().Name);
            return res is not null ? Ok(res) : NoContent();
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "An exception happened during {Method} method of {Controller}", nameof(GetCustomerWithMaxSpendOnDelivery), GetType().Name);
            return StatusCode(StatusCodes.Status500InternalServerError, $"{ex.Message}\n\r{ex.InnerException?.Message}");
        }
    }

    /// <summary>
    /// Получение списка отмененных заказов
    /// </summary>
    [HttpGet("orders/cancelled")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<IList<OrderDto>>> GetCancelledOrders()
    {
        logger.LogInformation("{Method} method of {Controller} is called", nameof(GetCancelledOrders), GetType().Name);
        try
        {
            var res = await service.GetCancelledOrders();
            logger.LogInformation("{Method} method of {Controller} executed successfully", nameof(GetCancelledOrders), GetType().Name);
            return res.Count > 0 ? Ok(res) : NoContent();
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "An exception happened during {Method} method of {Controller}", nameof(GetCancelledOrders), GetType().Name);
            return StatusCode(StatusCodes.Status500InternalServerError, $"{ex.Message}\n\r{ex.InnerException?.Message}");
        }
    }

    /// <summary>
    /// Получение топ популярных блюд среди доставленных заказов
    /// </summary>
    [HttpGet("dishes/top-delivered")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<IList<DishPopularityDto>>> GetTopMostOrderedDishesInDeliveredOrders([FromQuery] int count = 5)
    {
        logger.LogInformation("{Method} method of {Controller} is called with {Count} parameter", nameof(GetTopMostOrderedDishesInDeliveredOrders), GetType().Name, count);
        try
        {
            var res = await service.GetTopMostOrderedDishesInDeliveredOrders(count);
            logger.LogInformation("{Method} method of {Controller} executed successfully", nameof(GetTopMostOrderedDishesInDeliveredOrders), GetType().Name);
            return res.Count > 0 ? Ok(res) : NoContent();
        }
        catch (ArgumentException ex)
        {
            logger.LogWarning(ex, "Invalid count in {Method} method of {Controller}", nameof(GetTopMostOrderedDishesInDeliveredOrders), GetType().Name);
            return BadRequest(ex.Message);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "An exception happened during {Method} method of {Controller}", nameof(GetTopMostOrderedDishesInDeliveredOrders), GetType().Name);
            return StatusCode(StatusCodes.Status500InternalServerError, $"{ex.Message}\n\r{ex.InnerException?.Message}");
        }
    }

    /// <summary>
    /// Получение информации о заказах курьера за заданный период
    /// </summary>
    [HttpGet("couriers/{courierId:int}/orders")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<IList<OrderDto>>> GetCourierOrdersForPeriod(
        int courierId,
        [FromQuery] DateTime from,
        [FromQuery] DateTime to)
    {
        logger.LogInformation("{Method} method of {Controller} is called for courier {CourierId} ({From} - {To})", nameof(GetCourierOrdersForPeriod), GetType().Name, courierId, from, to);
        try
        {
            var res = await service.GetCourierOrdersForPeriod(courierId, from, to);
            logger.LogInformation("{Method} method of {Controller} executed successfully", nameof(GetCourierOrdersForPeriod), GetType().Name);
            return res.Count > 0 ? Ok(res) : NoContent();
        }
        catch (ArgumentException ex)
        {
            logger.LogWarning(ex, "Invalid period in {Method} method of {Controller}", nameof(GetCourierOrdersForPeriod), GetType().Name);
            return BadRequest(ex.Message);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "An exception happened during {Method} method of {Controller}", nameof(GetCourierOrdersForPeriod), GetType().Name);
            return StatusCode(StatusCodes.Status500InternalServerError, $"{ex.Message}\n\r{ex.InnerException?.Message}");
        }
    }

    /// <summary>
    /// Получение количества заказов, доставляемых каждым типом транспорта
    /// </summary>
    [HttpGet("orders/by-transport")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<IList<TransportOrderCountDto>>> GetOrderCountByTransportType()
    {
        logger.LogInformation("{Method} method of {Controller} is called", nameof(GetOrderCountByTransportType), GetType().Name);
        try
        {
            var res = await service.GetOrderCountByTransportType();
            logger.LogInformation("{Method} method of {Controller} executed successfully", nameof(GetOrderCountByTransportType), GetType().Name);
            return res.Count > 0 ? Ok(res) : NoContent();
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "An exception happened during {Method} method of {Controller}", nameof(GetOrderCountByTransportType), GetType().Name);
            return StatusCode(StatusCodes.Status500InternalServerError, $"{ex.Message}\n\r{ex.InnerException?.Message}");
        }
    }
}
