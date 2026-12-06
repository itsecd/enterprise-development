using AutoServiceLab.Application.Contracts.Dtos.OrderMechanics;
using AutoServiceLab.Application.Contracts.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace AutoServiceLab.Api.Controllers;

/// <summary>
/// Контроллер для управления механиками в заказе
/// </summary>
[ApiController]
[Route("api/ServiceOrders/{orderId}/mechanics")]
public class OrderMechanicsController(
    IOrderMechanicService service,
    ILogger<OrderMechanicsController> logger) : ControllerBase
{
    /// <summary>
    /// Добавить механика в заказ
    /// </summary>
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> AddMechanic(int orderId, [FromBody] AddMechanicToOrderDto dto)
    {
        try
        {
            logger.LogInformation("Назначение механика {MechanicId} на заказ {OrderId}", dto.MechanicId, orderId);
            await service.AddMechanicToOrderAsync(orderId, dto.MechanicId);
            return NoContent();
        }
        catch (KeyNotFoundException ex)
        {
            logger.LogWarning(ex, "Сущность не найдена");
            return NotFound(new { message = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            logger.LogWarning(ex, "Конфликт бизнес-правил");
            return Conflict(new { message = ex.Message });
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Ошибка при добавлении механика");
            return StatusCode(500, new { message = "Внутренняя ошибка сервера" });
        }
    }

    /// <summary>
    /// Удалить механика из заказа
    /// </summary>
    [HttpDelete("{mechanicId}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> RemoveMechanic(int orderId, int mechanicId)
    {
        try
        {
            logger.LogInformation(
                "Удаление механика {MechanicId} из заказа {OrderId}",
                mechanicId, orderId);

            await service.RemoveMechanicFromOrderAsync(orderId, mechanicId);
            return NoContent();
        }
        catch (KeyNotFoundException ex)
        {
            logger.LogWarning(ex, "Сущность не найдена");
            return NotFound(new { message = ex.Message });
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Ошибка при удалении механика");
            return StatusCode(500, new { message = "Внутренняя ошибка сервера" });
        }
    }
}