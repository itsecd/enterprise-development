using AutoServiceLab.Application.Contracts.Dtos.OrderWorks;
using AutoServiceLab.Application.Contracts.Interfaces;
using Microsoft.AspNetCore.Mvc;


namespace AutoServiceLab.Api.Controllers;

/// <summary>
/// Контроллер для управления работами в заказе
/// </summary>
[ApiController]
[Route("api/ServiceOrders/{orderId}/works")]
public class OrderWorksController(
    IOrderWorkService service,
    ILogger<OrderWorksController> logger) : ControllerBase
{
    /// <summary>
    /// Добавить работу в заказ
    /// </summary>
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> AddWork(int orderId, [FromBody] AddWorkToOrderDto dto)
    {
        try
        {
            logger.LogInformation("Добавление работы {WorkTypeId} в заказ {OrderId}", dto.WorkTypeId, orderId);
            await service.AddWorkToOrderAsync(orderId, dto.WorkTypeId);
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
            logger.LogError(ex, "Ошибка при добавлении работы");
            return StatusCode(500, new { message = "Внутренняя ошибка сервера" });
        }
    }

    /// <summary>
    /// Удалить работу из заказа
    /// </summary>
    [HttpDelete("{workTypeId}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> RemoveWork(int orderId, int workTypeId)
    {
        try
        {
            logger.LogInformation(
                "Удаление работы {WorkTypeId} из заказа {OrderId}",
                workTypeId, orderId);

            await service.RemoveWorkFromOrderAsync(orderId, workTypeId);
            return NoContent();
        }
        catch (KeyNotFoundException ex)
        {
            logger.LogWarning(ex, "Сущность не найдена");
            return NotFound(new { message = ex.Message });
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Ошибка при удалении работы");
            return StatusCode(500, new { message = "Внутренняя ошибка сервера" });
        }
    }
}