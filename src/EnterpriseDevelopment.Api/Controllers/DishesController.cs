using EnterpriseDevelopment.Application.Interfaces;
using EnterpriseDevelopment.Contracts.DTOs.Dishes;
using Microsoft.AspNetCore.Mvc;

namespace EnterpriseDevelopment.Api.Controllers;

/// <summary>
/// Контроллер для управления блюдами
/// </summary>
[ApiController]
[Route("dishes")]
public class DishesController(
    IDishService service,
    ILogger<DishesController> logger) : ControllerBase
{
    /// <summary>
    /// Получает все блюда
    /// </summary>
    /// <returns>Список блюд</returns>
    [HttpGet]
    public async Task<ActionResult<IEnumerable<DishDto>>> GetAll()
    {
        logger.LogInformation("Запрошен список блюд");

        var dishes = await service.GetAllAsync(HttpContext.RequestAborted);

        return Ok(dishes);
    }

    /// <summary>
    /// Получает блюдо по идентификатору
    /// </summary>
    /// <param name="id">Идентификатор блюда</param>
    /// <returns>Данные блюда</returns>
    [HttpGet("{id:int}")]
    public async Task<ActionResult<DishDto>> GetById(int id)
    {
        logger.LogInformation("Запрошено блюдо с ID {DishId}", id);

        var dish = await service.GetByIdAsync(id, HttpContext.RequestAborted);

        if (dish is null)
        {
            logger.LogWarning(
                "Блюдо с ID {DishId} не найдено", id);

            return NotFound();
        }

        return Ok(dish);
    }

    /// <summary>
    /// Создаёт блюдо
    /// </summary>
    /// <param name="dto">Данные нового блюда</param>
    /// <returns>Данные созданного блюда</returns>
    [HttpPost]
    public async Task<ActionResult<DishDto>> Create(CreateDishDto dto)
    {
        var dish = await service.CreateAsync(dto, HttpContext.RequestAborted);

        logger.LogInformation(
            "Создано блюдо с ID {DishId}", dish.Id);

        return CreatedAtAction(
            nameof(GetById),
            new { id = dish.Id },
            dish);
    }

    /// <summary>
    /// Обновляет блюдо
    /// </summary>
    /// <param name="id">Идентификатор блюда</param>
    /// <param name="dto">Новые данные блюда</param>
    /// <returns>Результат обновления</returns>
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, UpdateDishDto dto)
    {
        if (!await service.UpdateAsync(id, dto, HttpContext.RequestAborted))
        {
            logger.LogWarning(
                "Блюдо с ID {DishId} не найдено", id);

            return NotFound();
        }

        logger.LogInformation(
            "Обновлено блюдо с ID {DishId}", id);

        return NoContent();
    }

    /// <summary>
    /// Удаляет блюдо
    /// </summary>
    /// <param name="id">Идентификатор блюда</param>
    /// <returns>Результат удаления</returns>
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        if (!await service.DeleteAsync(id, HttpContext.RequestAborted))
        {
            logger.LogWarning(
                "Блюдо с ID {DishId} не найдено", id);

            return NotFound();
        }

        logger.LogInformation(
            "Удалено блюдо с ID {DishId}", id);

        return NoContent();
    }
}
