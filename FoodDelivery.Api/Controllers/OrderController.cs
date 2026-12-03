using FoodDelivery.Application.Contracts.Dto;
using FoodDelivery.Application.Contracts.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace FoodDelivery.Api.Controllers;

/// <summary>
/// Контроллер для CRUD-операций над заказами
/// </summary>
public class OrderController(
    IOrderService crudService,
    ILogger<OrderController> logger)
    : CrudControllerBase<OrderDto, OrderCreateUpdateDto, int>(crudService, logger)
{
    /// <summary>
    /// Получение списка позиций заказа по идентификатору заказа
    /// </summary>
    [HttpGet("{id}/items")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<IList<OrderItemDto>>> GetOrderItems(int id)
    {
        logger.LogInformation("{Method} method of {Controller} is called with {Id} parameter", nameof(GetOrderItems), GetType().Name, id);
        try
        {
            var res = await crudService.GetOrderItems(id);
            logger.LogInformation("{Method} method of {Controller} executed successfully", nameof(GetOrderItems), GetType().Name);
            return res.Count > 0 ? Ok(res) : NoContent();
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "An exception happened during {Method} method of {Controller}", nameof(GetOrderItems), GetType().Name);
            return StatusCode(StatusCodes.Status500InternalServerError, $"{ex.Message}\n\r{ex.InnerException?.Message}");
        }
    }
}
