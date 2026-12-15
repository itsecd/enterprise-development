using Microsoft.AspNetCore.Mvc;
using FoodDelivery.Application.Services;
using FoodDelivery.Contracts.Dishes;

namespace FoodDelivery.Api.Controllers;

/// <summary>
/// Контроллер для управления блюдами в меню ресторанов.
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class DishesController(IDishService dishService, ILogger<DishesController> logger) : ControllerBase
{
    /// <summary>
    /// Получить список всех блюд.
    /// </summary>
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<IReadOnlyList<DishDto>>> GetAll(CancellationToken cancellationToken)
    {
        try
        {
            logger.LogInformation("Запрос списка всех блюд");
            return Ok(await dishService.GetAllAsync(cancellationToken));
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Ошибка при получении списка блюд");
            return StatusCode(StatusCodes.Status500InternalServerError, new { Message = "Внутренняя ошибка сервера." });
        }
    }

    /// <summary>
    /// Получить блюдо по идентификатору.
    /// </summary>
    [HttpGet("{id:int}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<DishDto>> GetById(int id, CancellationToken cancellationToken)
    {
        try
        {
            logger.LogInformation("Запрос блюда с Id = {Id}", id);
            var dish = await dishService.GetByIdAsync(id, cancellationToken);
            if (dish is null)
            {
                logger.LogWarning("Блюдо с Id = {Id} не найдено", id);
                return NotFound(new { Message = $"Блюдо с Id = {id} не найдено." });
            }
            return Ok(dish);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Ошибка при получении блюда с Id = {Id}", id);
            return StatusCode(StatusCodes.Status500InternalServerError, new { Message = "Внутренняя ошибка сервера." });
        }
    }

    /// <summary>
    /// Добавить новое блюдо.
    /// </summary>
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<DishDto>> Create([FromBody] DishCreateUpdateDto dto, CancellationToken cancellationToken)
    {
        try
        {
            logger.LogInformation("Создание нового блюда: {Name} для ресторана {RestaurantId}", dto.Name, dto.RestaurantId);
            var created = await dishService.CreateAsync(dto, cancellationToken);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }
        catch (ArgumentException ex)
        {
            logger.LogWarning("Ошибка валидации при создании блюда: {Message}", ex.Message);
            return BadRequest(new { Message = ex.Message });
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Ошибка при создании блюда");
            return StatusCode(StatusCodes.Status500InternalServerError, new { Message = "Внутренняя ошибка сервера." });
        }
    }

    /// <summary>
    /// Обновить информацию о блюде.
    /// </summary>
    [HttpPut("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> Update(int id, [FromBody] DishCreateUpdateDto dto, CancellationToken cancellationToken)
    {
        try
        {
            logger.LogInformation("Обновление блюда с Id = {Id}", id);
            if (!await dishService.UpdateAsync(id, dto, cancellationToken))
            {
                logger.LogWarning("Блюдо с Id = {Id} не найдено для обновления", id);
                return NotFound(new { Message = $"Блюдо с Id = {id} не найдено." });
            }
            return NoContent();
        }
        catch (ArgumentException ex)
        {
            logger.LogWarning("Ошибка валидации при обновлении блюда Id = {Id}: {Message}", id, ex.Message);
            return BadRequest(new { Message = ex.Message });
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Ошибка при обновлении блюда с Id = {Id}", id);
            return StatusCode(StatusCodes.Status500InternalServerError, new { Message = "Внутренняя ошибка сервера." });
        }
    }

    /// <summary>
    /// Удалить блюдо по идентификатору.
    /// </summary>
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        try
        {
            logger.LogInformation("Удаление блюда с Id = {Id}", id);
            await dishService.DeleteAsync(id, cancellationToken);
            return NoContent();
        }
        catch (KeyNotFoundException ex)
        {
            logger.LogWarning("Блюдо с Id = {Id} не найдено для удаления", id);
            return NotFound(new { Message = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            logger.LogWarning("Конфликт при удалении блюда с Id = {Id}: {Message}", id, ex.Message);
            return Conflict(new { Message = ex.Message });
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Ошибка при удалении блюда с Id = {Id}", id);
            return StatusCode(StatusCodes.Status500InternalServerError, new { Message = "Внутренняя ошибка сервера." });
        }
    }
}