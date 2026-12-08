using FoodDelivery.Application;
using FoodDelivery.Contracts;
using Microsoft.AspNetCore.Mvc;

namespace FoodDelivery.Api.Controllers;

/// <summary>
/// Запросы для работы с блюдами.
/// </summary>
/// <param name="service">Сервис для работы с данными блюд.</param>
[ApiController]
[Route("api/dishes")]
public class DishController(DishService service) : ControllerBase
{
    /// <summary>
    /// Возвращает список блюд.
    /// </summary>
    [HttpGet]
    public ActionResult<IReadOnlyList<DishDto>> GetAll() => Ok(service.GetAll());

    /// <summary>
    /// Возвращает блюдо по идентификатору <paramref name="id"/>.
    /// </summary>
    /// <param name="id">Идентификатор блюда.</param>
    [HttpGet("{id:int}")]
    public ActionResult<DishDto> GetById(int id) => Ok(service.GetById(id));

    /// <summary>
    /// Создаёт блюдо по данным <paramref name="dto"/>.
    /// </summary>
    /// <param name="dto">Данные для создания блюда.</param>
    [HttpPost]
    public ActionResult<DishDto> Create(DishDto dto)
    {
        var created = service.Create(dto);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    /// <summary>
    /// Изменяет блюдо с идентификатором <paramref name="id"/> по данным <paramref name="dto"/>.
    /// </summary>
    /// <param name="id">Идентификатор блюда.</param>
    /// <param name="dto">Новые данные блюда.</param>
    [HttpPut("{id:int}")]
    public IActionResult Update(int id, DishDto dto)
    {
        service.Update(id, dto);
        return NoContent();
    }

    /// <summary>
    /// Удаляет блюдо с идентификатором <paramref name="id"/>.
    /// </summary>
    /// <param name="id">Идентификатор блюда.</param>
    [HttpDelete("{id:int}")]
    public IActionResult Delete(int id)
    {
        service.Delete(id);
        return NoContent();
    }
}
