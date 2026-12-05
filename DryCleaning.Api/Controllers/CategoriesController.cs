using DryCleaning.Contracts.Dto;
using DryCleaning.Contracts.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace DryCleaning.Api.Controllers;

/// <summary>Операции API для категорий изделий.</summary>
[ApiController]
[ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
[Route("api/[controller]")]
public class CategoriesController(IItemCategoryService service) : ControllerBase
{
    /// <summary>Возвращает список категорий изделий.</summary>
    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<ItemCategoryDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<ItemCategoryDto>>> GetAll() => Ok(await service.GetAllAsync());

    /// <summary>Возвращает категорию по идентификатору.</summary>
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(ItemCategoryDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ItemCategoryDto>> GetById(int id)
    {
        var c = await service.GetByIdAsync(id);
        return c is null ? NotFound() : Ok(c);
    }

    /// <summary>Возвращает до пяти наиболее и наименее популярных категорий за год до указанной даты.</summary>
    [HttpGet("popularity")]
    [ProducesResponseType(typeof(CategoryPopularityDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<CategoryPopularityDto>> GetPopularity([FromQuery] DateTime end) =>
        Ok(await service.GetPopularityAsync(end));

    /// <summary>Создаёт категорию.</summary>
    [HttpPost]
    [ProducesResponseType(typeof(ItemCategoryDto), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status415UnsupportedMediaType)]
    public async Task<ActionResult<ItemCategoryDto>> Create(ItemCategoryEditDto request)
    {
        var c = await service.AddAsync(request);
        return CreatedAtAction(nameof(GetById), new { id = c.CategoryId }, c);
    }

    /// <summary>Обновляет данные категории.</summary>
    [HttpPut("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status415UnsupportedMediaType)]
    public async Task<IActionResult> Update(int id, ItemCategoryEditDto request) =>
        await service.UpdateAsync(id, request) ? NoContent() : NotFound();

    /// <summary>Удаляет категорию.</summary>
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Delete(int id) =>
        await service.DeleteAsync(id) ? NoContent() : NotFound();
}
