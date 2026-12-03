using FoodDelivery.Application.Contracts.Categories;
using Microsoft.AspNetCore.Mvc;

namespace FoodDelivery.Api.Controllers;

/// <summary>
/// Контроллер управления категориями блюд.
/// </summary>
/// <param name="categoryService">Сервис управления категориями.</param>
[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class CategoriesController(ICategoryService categoryService) : ControllerBase
{
    /// <summary>
    /// Возвращает список всех категорий блюд.
    /// </summary>
    /// <returns>Коллекция категорий.</returns>
    [HttpGet]
    [ProducesResponseType<IReadOnlyList<CategoryDto>>(StatusCodes.Status200OK)]
    public ActionResult<IReadOnlyList<CategoryDto>> GetAll()
    {
        return Ok(categoryService.GetAll());
    }

    /// <summary>
    /// Возвращает категорию блюда по идентификатору.
    /// </summary>
    /// <param name="id">Идентификатор категории.</param>
    /// <returns>Найденная категория.</returns>
    [HttpGet("{id:int}")]
    [ProducesResponseType<CategoryDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public ActionResult<CategoryDto> Get(int id)
    {
        return Ok(categoryService.Get(id));
    }

    /// <summary>
    /// Создаёт новую категорию блюд.
    /// </summary>
    /// <param name="dto">Данные новой категории.</param>
    /// <returns>Созданная категория.</returns>
    [HttpPost]
    [ProducesResponseType<CategoryDto>(StatusCodes.Status201Created)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    public ActionResult<CategoryDto> Create([FromBody] CategoryCreateUpdateDto dto)
    {
        var created = categoryService.Create(dto);
        return CreatedAtAction(nameof(Get), new { id = created.Id }, created);
    }

    /// <summary>
    /// Обновляет существующую категорию блюд.
    /// </summary>
    /// <param name="id">Идентификатор категории.</param>
    /// <param name="dto">Обновлённые данные категории.</param>
    /// <returns>Обновлённая категория.</returns>
    [HttpPut("{id:int}")]
    [ProducesResponseType<CategoryDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public ActionResult<CategoryDto> Update(int id, [FromBody] CategoryCreateUpdateDto dto)
    {
        return Ok(categoryService.Update(id, dto));
    }

    /// <summary>
    /// Удаляет категорию блюд по идентификатору.
    /// </summary>
    /// <param name="id">Идентификатор удаляемой категории.</param>
    /// <returns>Результат удаления без содержимого.</returns>
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public IActionResult Delete(int id)
    {
        categoryService.Delete(id);
        return NoContent();
    }
}
