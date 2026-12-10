using DryCleaning.Contracts.Dtos;
using DryCleaning.Domain.Models;
using DryCleaning.Infrastructure.Repositories;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DryCleaning.Api.Controllers;

/// <summary>
/// Контроллер категорий
/// </summary>
/// <param name="repository">Репозиторий категорий</param>
/// <param name="logger">Логгер контроллера категорий</param>
[ApiController]
[Route("api/[controller]")]
public class CategoriesController(ICategoryRepository repository, ILogger<CategoriesController> logger) : ControllerBase
{
    /// <summary>
    /// Получить все категории
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<CategoryDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<CategoryDto>>> GetAll(CancellationToken ct)
    {
        logger.LogInformation("Запрос всего списка объектов(категорий)");
        var categories = await repository.GetAllAsync(ct);

        var result = categories.Select(c => new CategoryDto(c.Id, c.Name, c.CleaningType, c.Price));

        return Ok(result);
    }

    /// <summary>
    /// Получить категорию по Id
    /// </summary>
    /// <param name="id">Уникальный идентификатор категории</param>
    /// <param name="ct">Токен отмены</param>
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(CategoryDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<CategoryDto>> GetById(int id, CancellationToken ct)
    {
        logger.LogInformation("Запрос конкретного объекта(категории) из доступных");
        var category = await repository.GetByIdAsync(id, ct);
        if (category == null)
        {
            logger.LogWarning("Категория с Id = {id} отсутствует", id);
            return NotFound(new { message = $"Категория с Id = {id} не найдена" });
        }

        var result = new CategoryDto(category.Id, category.Name, category.CleaningType, category.Price);
        return Ok(result);
    }

    /// <summary>
    /// Создать новую категорию
    /// </summary>
    /// <param name="dto">Данные для создания категории</param>
    /// <param name="ct">Токен отмены</param>
    [HttpPost]
    [ProducesResponseType(typeof(CategoryDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<CategoryDto>> Create([FromBody] CreateCategoryDto dto, CancellationToken ct)
    {
        logger.LogInformation("Создание нового объекта(категории)");
        var category = new Category
        {
            Name = dto.Name,
            CleaningType = dto.CleaningType,
            Price = dto.Price
        };

        await repository.AddAsync(category, ct);

        var result = new CategoryDto(category.Id, category.Name, category.CleaningType, category.Price);
        return CreatedAtAction(nameof(GetById), new { id = category.Id }, result);
    }

    /// <summary>
    /// Обновить категорию
    /// </summary>
    /// <param name="id">Уникальный идентификатор категории</param>
    /// <param name="dto">Обновленные данные категории</param>
    /// <param name="ct">Токен отмены</param>
    [HttpPut("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateCategoryDto dto, CancellationToken ct)
    {
        logger.LogInformation("Обновление объекта(категории)");
        var category = await repository.GetByIdAsync(id, ct);
        if (category == null)
        {
            logger.LogWarning("Категория с Id = {id} отсутствует", id);
            return NotFound(new { message = $"Категория с Id = {id} не найдена" });
        }

        category.Name = dto.Name;
        category.CleaningType = dto.CleaningType;
        category.Price = dto.Price;

        await repository.UpdateAsync(category, ct);
        return NoContent();
    }

    /// <summary>
    /// Удалить категорию
    /// </summary>
    /// <param name="id">Уникальный идентификатор категории</param>
    /// <param name="ct">Токен отмены</param>
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        logger.LogInformation("Удаление объекта(категории)");
        var category = await repository.GetByIdAsync(id, ct);
        if (category == null)
        {
            logger.LogWarning("Категория с Id = {id} отсутствует", id);
            return NotFound(new { message = $"Категория с Id = {id} не найдена" });
        }

        try
        {
            await repository.DeleteAsync(id, ct);
            return NoContent();
        }
        catch (DbUpdateException)
        {
            logger.LogWarning("Невозможно удалить категорию с Id = {id}, так как к ней привязаны изделия", id);
            return Conflict(new { message = $"Невозможно удалить категорию с Id = {id}, так как к ней привязаны изделия" });
        }
    }
}
