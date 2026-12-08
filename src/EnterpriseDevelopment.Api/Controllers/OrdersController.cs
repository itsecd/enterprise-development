using EnterpriseDevelopment.Application.Interfaces;
using EnterpriseDevelopment.Contracts.DTOs.Orders;
using Microsoft.AspNetCore.Mvc;

namespace EnterpriseDevelopment.Api.Controllers;

/// <summary>
/// Контроллер для управления заказами
/// </summary>
[ApiController]
[Route("orders")]
public class OrdersController(
    IOrderService service,
    ILogger<OrdersController> logger) : ControllerBase
{
    /// <summary>
    /// Получает все заказы
    /// </summary>
    /// <returns>Список заказов</returns>
    [HttpGet]
    public async Task<ActionResult<IEnumerable<OrderDto>>> GetAll()
    {
        logger.LogInformation("Запрошен список заказов");

        var orders = await service.GetAllAsync(HttpContext.RequestAborted);

        return Ok(orders);
    }

    /// <summary>
    /// Получает заказ по идентификатору
    /// </summary>
    /// <param name="id">Идентификатор заказа</param>
    /// <returns>Данные заказа</returns>
    [HttpGet("{id:int}")]
    public async Task<ActionResult<OrderDto>> GetById(int id)
    {
        logger.LogInformation("Запрошен заказ с ID {OrderId}", id);

        var order = await service.GetByIdAsync(id, HttpContext.RequestAborted);

        if (order is null)
        {
            logger.LogWarning(
                "Заказ с ID {OrderId} не найден", id);

            return NotFound();
        }

        return Ok(order);
    }

    /// <summary>
    /// Создаёт заказ
    /// </summary>
    /// <param name="dto">Данные нового заказа</param>
    /// <returns>Данные созданного заказа</returns>
    [HttpPost]
    public async Task<ActionResult<OrderDto>> Create(CreateOrderDto dto)
    {
        var order = await service.CreateAsync(dto, HttpContext.RequestAborted);

        logger.LogInformation(
            "Создан заказ с ID {OrderId}", order.Id);

        return CreatedAtAction(
            nameof(GetById),
            new { id = order.Id },
            order);
    }

    /// <summary>
    /// Обновляет заказ
    /// </summary>
    /// <param name="id">Идентификатор заказа</param>
    /// <param name="dto">Новые данные заказа</param>
    /// <returns>Результат обновления</returns>
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, UpdateOrderDto dto)
    {
        if (!await service.UpdateAsync(id, dto, HttpContext.RequestAborted))
        {
            logger.LogWarning(
                "Заказ с ID {OrderId} не найден", id);

            return NotFound();
        }

        logger.LogInformation(
            "Обновлён заказ с ID {OrderId}", id);

        return NoContent();
    }

    /// <summary>
    /// Удаляет заказ
    /// </summary>
    /// <param name="id">Идентификатор заказа</param>
    /// <returns>Результат удаления</returns>
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        if (!await service.DeleteAsync(id, HttpContext.RequestAborted))
        {
            logger.LogWarning(
                "Заказ с ID {OrderId} не найден", id);

            return NotFound();
        }

        logger.LogInformation(
            "Удалён заказ с ID {OrderId}", id);

        return NoContent();
    }
}
