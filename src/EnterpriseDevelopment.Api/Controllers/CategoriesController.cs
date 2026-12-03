using EnterpriseDevelopment.Application.Interfaces;
using EnterpriseDevelopment.Contracts.DTOs.Categories;
using Microsoft.AspNetCore.Mvc;

namespace EnterpriseDevelopment.Api.Controllers;

/// <summary>
/// Контроллер для управления категориями блюд
/// </summary>
[ApiController]
[Route("categories")]
public class CategoriesController(
    ICategoryService service,
    ILogger<CategoriesController> logger) : ControllerBase
{
    /// <summary>
    /// Получает все категории блюд
    /// </summary>
    /// <returns>Список категорий</returns>
    [HttpGet]
    public async Task<ActionResult<IEnumerable<CategoryDto>>> GetAll()
    {
        logger.LogInformation("Запрошен список категорий блюд");

        var categories = await service.GetAllAsync(HttpContext.RequestAborted);

        return Ok(categories);
    }

    /// <summary>
    /// Получает категорию по идентификатору
    /// </summary>
    /// <param name="id">Идентификатор категории</param>
    /// <returns>Данные категории</returns>
    [HttpGet("{id:int}")]
    public async Task<ActionResult<CategoryDto>> GetById(int id)
    {
        logger.LogInformation("Запрошена категория с ID {CategoryId}", id);

        var category = await service.GetByIdAsync(id, HttpContext.RequestAborted);

        if (category is null)
        {
            logger.LogWarning("Категория с ID {CategoryId} не найдена", id);
            return NotFound();
        }

        return Ok(category);
    }

    /// <summary>
    /// Создаёт категорию блюд
    /// </summary>
    /// <param name="dto">Данные новой категории</param>
    /// <returns>Данные созданной категории</returns>
    [HttpPost]
    public async Task<ActionResult<CategoryDto>> Create(CreateCategoryDto dto)
    {
        var category = await service.CreateAsync(dto, HttpContext.RequestAborted);

        logger.LogInformation(
            "Создана категория с ID {CategoryId}", category.Id);

        return CreatedAtAction(
            nameof(GetById),
            new { id = category.Id },
            category);
    }

    /// <summary>
    /// Обновляет категорию блюд
    /// </summary>
    /// <param name="id">Идентификатор категории</param>
    /// <param name="dto">Новые данные категории</param>
    /// <returns>Результат обновления</returns>
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, UpdateCategoryDto dto)
    {
        if (!await service.UpdateAsync(id, dto, HttpContext.RequestAborted))
        {
            logger.LogWarning(
                "Категория с ID {CategoryId} не найдена", id);

            return NotFound();
        }

        logger.LogInformation(
            "Обновлена категория с ID {CategoryId}", id);

        return NoContent();
    }

    /// <summary>
    /// Удаляет категорию блюд
    /// </summary>
    /// <param name="id">Идентификатор категории</param>
    /// <returns>Результат удаления</returns>
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        if (!await service.DeleteAsync(id, HttpContext.RequestAborted))
        {
            logger.LogWarning(
                "Категория с ID {CategoryId} не найдена", id);

            return NotFound();
        }

        logger.LogInformation(
            "Удалена категория с ID {CategoryId}", id);

        return NoContent();
    }
}
