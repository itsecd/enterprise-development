using FoodDelivery.Application.Contracts.Dishes;
using Microsoft.AspNetCore.Mvc;

namespace FoodDelivery.Api.Controllers;

/// <summary>
/// Контроллер управления блюдами меню.
/// </summary>
/// <param name="dishService">Сервис управления блюдами.</param>
[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class DishesController(IDishService dishService) : ControllerBase
{
    /// <summary>
    /// Возвращает список всех блюд.
    /// </summary>
    /// <returns>Коллекция блюд.</returns>
    [HttpGet]
    [ProducesResponseType<IReadOnlyList<DishDto>>(StatusCodes.Status200OK)]
    public ActionResult<IReadOnlyList<DishDto>> GetAll()
    {
        return Ok(dishService.GetAll());
    }

    /// <summary>
    /// Возвращает блюдо по идентификатору.
    /// </summary>
    /// <param name="id">Идентификатор блюда.</param>
    /// <returns>Найденное блюдо.</returns>
    [HttpGet("{id:int}")]
    [ProducesResponseType<DishDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public ActionResult<DishDto> Get(int id)
    {
        return Ok(dishService.Get(id));
    }

    /// <summary>
    /// Создаёт новое блюдо.
    /// </summary>
    /// <param name="dto">Данные нового блюда.</param>
    /// <returns>Созданное блюдо.</returns>
    [HttpPost]
    [ProducesResponseType<DishDto>(StatusCodes.Status201Created)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public ActionResult<DishDto> Create([FromBody] DishCreateUpdateDto dto)
    {
        var created = dishService.Create(dto);
        return CreatedAtAction(nameof(Get), new { id = created.Id }, created);
    }

    /// <summary>
    /// Обновляет данные существующего блюда.
    /// </summary>
    /// <param name="id">Идентификатор блюда.</param>
    /// <param name="dto">Обновлённые данные блюда.</param>
    /// <returns>Обновлённое блюдо.</returns>
    [HttpPut("{id:int}")]
    [ProducesResponseType<DishDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public ActionResult<DishDto> Update(int id, [FromBody] DishCreateUpdateDto dto)
    {
        return Ok(dishService.Update(id, dto));
    }

    /// <summary>
    /// Удаляет блюдо по идентификатору.
    /// </summary>
    /// <param name="id">Идентификатор удаляемого блюда.</param>
    /// <returns>Результат удаления без содержимого.</returns>
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public IActionResult Delete(int id)
    {
        dishService.Delete(id);
        return NoContent();
    }
}
