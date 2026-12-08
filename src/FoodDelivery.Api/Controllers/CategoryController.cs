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
public class CategoryController(CategoryService service) : ControllerBase
{
    /// <summary>
    /// Возвращает список категорий блюд.
    /// </summary>
    [HttpGet]
    public ActionResult<IReadOnlyList<CategoryDto>> GetAll() => Ok(service.GetAll());

    /// <summary>
    /// Возвращает категорию блюд по идентификатору <paramref name="id"/>.
    /// </summary>
    /// <param name="id">Идентификатор категории блюд.</param>
    [HttpGet("{id:int}")]
    public ActionResult<CategoryDto> GetById(int id) => Ok(service.GetById(id));

    /// <summary>
    /// Создаёт категорию блюд по данным <paramref name="dto"/>.
    /// </summary>
    /// <param name="dto">Данные для создания категории блюд.</param>
    [HttpPost]
    public ActionResult<CategoryDto> Create(CategoryDto dto)
    {
        var created = service.Create(dto);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    /// <summary>
    /// Изменяет категорию блюд с идентификатором <paramref name="id"/> по данным <paramref name="dto"/>.
    /// </summary>
    /// <param name="id">Идентификатор категории блюд.</param>
    /// <param name="dto">Новые данные категории блюд.</param>
    [HttpPut("{id:int}")]
    public IActionResult Update(int id, CategoryDto dto)
    {
        service.Update(id, dto);
        return NoContent();
    }

    /// <summary>
    /// Удаляет категорию блюд с идентификатором <paramref name="id"/>.
    /// </summary>
    /// <param name="id">Идентификатор категории блюд.</param>
    [HttpDelete("{id:int}")]
    public IActionResult Delete(int id)
    {
        service.Delete(id);
        return NoContent();
    }
}
