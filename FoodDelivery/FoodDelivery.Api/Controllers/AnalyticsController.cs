using FoodDelivery.Contracts.Dtos;
using FoodDelivery.Contracts.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace FoodDelivery.Api.Controllers;

/// <summary>
/// Контроллер аналитики службы доставки
/// </summary>
/// <param name="service">Сервис аналитики</param>
[ApiController]
[Route("api/analytics")]
public sealed class AnalyticsController(IAnalyticsService service)
    : ControllerBase
{
    /// <summary>
    /// Получить топ-5 ресторанов по количеству заказов
    /// </summary>
    /// <returns>Список из 5 ресторанов</returns>
    [HttpGet("top-restaurants")]
    public async Task<ActionResult<IReadOnlyList<TopRestaurantDto>>> GetTopRestaurants()
    {
        return Ok(await service.GetTopFiveRestaurantsByOrderCountAsync());
    }

    /// <summary>
    /// Получить заказы с минимальным временем доставки
    /// </summary>
    /// <returns>Минимальная длительность доставки и список заказов</returns>
    [HttpGet("min-delivery-time")]
    public async Task<IActionResult> GetMinDeliveryTime()
    {
        var result = await service.GetOrdersWithMinDeliveryTimeAsync();

        return Ok(new
        {
            result.MinDuration,
            result.Orders
        });
    }

    /// <summary>
    /// Получить клиентов заданного ресторана, отсортированных по имени
    /// </summary>
    /// <param name="restaurantId">Идентификатор ресторана</param>
    /// <returns>Список клиентов ресторана</returns>
    [HttpGet("restaurant-customers/{restaurantId:int}")]
    public async Task<ActionResult<IReadOnlyList<CustomerDto>>> GetRestaurantCustomers(
        int restaurantId)
    {
        return Ok(await service
            .GetCustomersByRestaurantOrderedByNameAsync(restaurantId));
    }

    /// <summary>
    /// Получить информацию по заказам категорий блюд за период
    /// </summary>
    /// <param name="startDate">Начало периода</param>
    /// <param name="endDate">Конец периода</param>
    /// <returns>Статистика заказов по каждой категории блюд</returns>
    [HttpGet("category-summary")]
    public async Task<ActionResult<IReadOnlyList<CategoryOrderSummaryDto>>> GetCategorySummary(
        [FromQuery] DateTime startDate,
        [FromQuery] DateTime endDate)
    {
        if (startDate > endDate)
            return BadRequest("Начало периода не может быть позже его окончания");

        return Ok(await service
            .GetOrderSummaryByCategoryForPeriodAsync(startDate, endDate));
    }

    /// <summary>
    /// Получить клиента с максимальной общей суммой заказов
    /// </summary>
    /// <returns>Данные клиента с наибольшими тратами</returns>
    [HttpGet("top-customer")]
    public async Task<ActionResult<TopCustomerDto>> GetTopCustomer()
    {
        var result = await service.GetCustomerWithMaxTotalSpentAsync();
        if (result is null) return NotFound();

        return Ok(result);
    }
}