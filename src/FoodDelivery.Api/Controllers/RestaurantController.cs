using FoodDelivery.Application;
using FoodDelivery.Contracts;
using Microsoft.AspNetCore.Mvc;

namespace FoodDelivery.Api.Controllers;

/// <summary>
/// Запросы для работы с ресторанами.
/// </summary>
/// <param name="service">Сервис для работы с данными ресторанов.</param>
[ApiController]
[Route("api/restaurants")]
public class RestaurantController(RestaurantService service) : ControllerBase
{
    /// <summary>
    /// Возвращает список ресторанов.
    /// </summary>
    [HttpGet]
    public ActionResult<IReadOnlyList<RestaurantDto>> GetAll() => Ok(service.GetAll());

    /// <summary>
    /// Возвращает ресторан по идентификатору <paramref name="id"/>.
    /// </summary>
    /// <param name="id">Идентификатор ресторана.</param>
    [HttpGet("{id:int}")]
    public ActionResult<RestaurantDto> GetById(int id) => Ok(service.GetById(id));

    /// <summary>
    /// Создаёт ресторан по данным <paramref name="dto"/>.
    /// </summary>
    /// <param name="dto">Данные для создания ресторана.</param>
    [HttpPost]
    public ActionResult<RestaurantDto> Create(RestaurantDto dto)
    {
        var created = service.Create(dto);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    /// <summary>
    /// Изменяет ресторан с идентификатором <paramref name="id"/> по данным <paramref name="dto"/>.
    /// </summary>
    /// <param name="id">Идентификатор ресторана.</param>
    /// <param name="dto">Новые данные ресторана.</param>
    [HttpPut("{id:int}")]
    public IActionResult Update(int id, RestaurantDto dto)
    {
        service.Update(id, dto);
        return NoContent();
    }

    /// <summary>
    /// Удаляет ресторан с идентификатором <paramref name="id"/>.
    /// </summary>
    /// <param name="id">Идентификатор ресторана.</param>
    [HttpDelete("{id:int}")]
    public IActionResult Delete(int id)
    {
        service.Delete(id);
        return NoContent();
    }
}
