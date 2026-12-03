using FoodDelivery.Application.Contracts.Dto;
using FoodDelivery.Application.Contracts.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace FoodDelivery.Api.Controllers;

/// <summary>
/// Контроллер для CRUD-операций над клиентами
/// </summary>
public class CustomerController(
    ICustomerService crudService,
    ILogger<CustomerController> logger)
    : CrudControllerBase<CustomerDto, CustomerCreateUpdateDto, int>(crudService, logger)
{
    /// <summary>
    /// Получение истории заказов клиента по идентификатору
    /// </summary>
    [HttpGet("{id}/orders")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<IList<OrderDto>>> GetOrders(int id)
    {
        logger.LogInformation("{Method} method of {Controller} is called with {Id} parameter", nameof(GetOrders), GetType().Name, id);
        try
        {
            var res = await crudService.GetOrders(id);
            logger.LogInformation("{Method} method of {Controller} executed successfully", nameof(GetOrders), GetType().Name);
            return res.Count > 0 ? Ok(res) : NoContent();
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "An exception happened during {Method} method of {Controller}", nameof(GetOrders), GetType().Name);
            return StatusCode(StatusCodes.Status500InternalServerError, $"{ex.Message}\n\r{ex.InnerException?.Message}");
        }
    }
}
