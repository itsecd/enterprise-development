using FoodDelivery.Application.Contracts.Dishes;
using Microsoft.AspNetCore.Mvc;

namespace FoodDelivery.Api.Controllers;

/// <summary>
/// Контроллер управления блюдами меню.
/// </summary>
/// <param name="dishService">Сервис управления блюдами.</param>
/// <param name="logger">Логгер контроллера блюд.</param>
[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class DishesController(
    IDishService dishService,
    ILogger<DishesController> logger) : ControllerBase
{
    /// <summary>
    /// Возвращает список всех блюд.
    /// </summary>
    /// <returns>Коллекция блюд.</returns>
    [HttpGet]
    [EndpointSummary("Получить все блюда")]
    [EndpointDescription("Возвращает полный список блюд меню с их категориями.")]
    [ProducesResponseType<IReadOnlyList<DishDto>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<DishDto>>> GetAll()
    {
        logger.LogInformation("Запрос на получение списка всех блюд.");
        var dishes = await dishService.GetAllAsync();
        logger.LogInformation("Возвращено блюд: {Count}.", dishes.Count);
        return Ok(dishes);
    }

    /// <summary>
    /// Возвращает блюдо по идентификатору.
    /// </summary>
    /// <param name="id">Идентификатор блюда.</param>
    /// <returns>Найденное блюдо.</returns>
    [HttpGet("{id:int}")]
    [EndpointSummary("Получить блюдо по ID")]
    [EndpointDescription("Возвращает данные блюда и его категории по идентификатору.")]
    [ProducesResponseType<DishDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<DishDto>> Get(int id)
    {
        logger.LogInformation("Запрос на получение блюда с ID {DishId}.", id);
        var dish = await dishService.GetAsync(id);
        return Ok(dish);
    }

    /// <summary>
    /// Создаёт новое блюдо.
    /// </summary>
    /// <param name="dto">Данные нового блюда.</param>
    /// <returns>Созданное блюдо.</returns>
    [HttpPost]
    [EndpointSummary("Создать блюдо")]
    [EndpointDescription("Добавляет новое блюдо в меню с привязкой к существующей категории.")]
    [ProducesResponseType<DishDto>(StatusCodes.Status201Created)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<DishDto>> Create([FromBody] DishCreateUpdateDto dto)
    {
        logger.LogInformation("Запрос на создание блюда {DishTitle} (CategoryId={CategoryId}).", dto.Title, dto.CategoryId);
        var created = await dishService.CreateAsync(dto);
        logger.LogInformation("Блюдо с ID {DishId} успешно создано.", created.Id);
        return CreatedAtAction(nameof(Get), new { id = created.Id }, created);
    }

    /// <summary>
    /// Обновляет данные существующего блюда.
    /// </summary>
    /// <param name="id">Идентификатор блюда.</param>
    /// <param name="dto">Обновлённые данные блюда.</param>
    /// <returns>Обновлённое блюдо.</returns>
    [HttpPut("{id:int}")]
    [EndpointSummary("Обновить блюдо")]
    [EndpointDescription("Обновляет название, вес, цену и категорию существующего блюда.")]
    [ProducesResponseType<DishDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<DishDto>> Update(int id, [FromBody] DishCreateUpdateDto dto)
    {
        logger.LogInformation("Запрос на обновление блюда с ID {DishId}.", id);
        var updated = await dishService.UpdateAsync(id, dto);
        logger.LogInformation("Блюдо с ID {DishId} успешно обновлено.", id);
        return Ok(updated);
    }

    /// <summary>
    /// Удаляет блюдо по идентификатору.
    /// </summary>
    /// <param name="id">Идентификатор удаляемого блюда.</param>
    /// <returns>Результат удаления без содержимого.</returns>
    [HttpDelete("{id:int}")]
    [EndpointSummary("Удалить блюдо")]
    [EndpointDescription("Удаляет блюдо из меню, если оно не используется в существующих заказах.")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Delete(int id)
    {
        logger.LogInformation("Запрос на удаление блюда с ID {DishId}.", id);
        await dishService.DeleteAsync(id);
        logger.LogInformation("Блюдо с ID {DishId} успешно удалено.", id);
        return NoContent();
    }
}
