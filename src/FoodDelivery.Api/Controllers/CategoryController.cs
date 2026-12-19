using FoodDelivery.Application;
using FoodDelivery.Contracts;
using Microsoft.AspNetCore.Mvc;

namespace FoodDelivery.Api.Controllers;

/// <summary>
/// Запросы для работы с категориями.
/// </summary>
/// <param name="service">Сервис для работы с данными категорий блюд.</param>
[ApiController]
[Route("api/categories")]
public class CategoryController(ICategoryService service) : ControllerBase
{
    /// <summary>
    /// Возвращает список категорий блюд.
    /// </summary>
    /// <param name="cancellationToken">Токен отмены HTTP-запроса.</param>
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<CategoryDto>>> GetAll(CancellationToken cancellationToken)
        => Ok(await service.GetAllAsync(cancellationToken));

    /// <summary>
    /// Возвращает категорию блюд по идентификатору <paramref name="id"/>.
    /// </summary>
    /// <param name="id">Идентификатор категории блюд.</param>
    /// <param name="cancellationToken">Токен отмены HTTP-запроса.</param>
    [HttpGet("{id:int}")]
    public async Task<ActionResult<CategoryDto>> GetById(int id, CancellationToken cancellationToken)
        => Ok(await service.GetByIdAsync(id, cancellationToken));

    /// <summary>
    /// Создаёт категорию блюд по данным <paramref name="dto"/>.
    /// </summary>
    /// <param name="dto">Данные для создания категории блюд.</param>
    /// <param name="cancellationToken">Токен отмены HTTP-запроса.</param>
    [HttpPost]
    public async Task<ActionResult<CategoryDto>> Create(CategoryCreateUpdateDto dto, CancellationToken cancellationToken)
    {
        var created = await service.CreateAsync(dto, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    /// <summary>
    /// Изменяет категорию блюд с идентификатором <paramref name="id"/> по данным <paramref name="dto"/>.
    /// </summary>
    /// <param name="id">Идентификатор категории блюд.</param>
    /// <param name="dto">Новые данные категории блюд.</param>
    /// <param name="cancellationToken">Токен отмены HTTP-запроса.</param>
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, CategoryCreateUpdateDto dto, CancellationToken cancellationToken)
    {
        await service.UpdateAsync(id, dto, cancellationToken);
        return NoContent();
    }

    /// <summary>
    /// Удаляет категорию блюд с идентификатором <paramref name="id"/>.
    /// </summary>
    /// <param name="id">Идентификатор категории блюд.</param>
    /// <param name="cancellationToken">Токен отмены HTTP-запроса.</param>
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        await service.DeleteAsync(id, cancellationToken);
        return NoContent();
    }
}
