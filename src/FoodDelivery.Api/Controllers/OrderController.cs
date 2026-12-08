using FoodDelivery.Application;
using FoodDelivery.Contracts;
using Microsoft.AspNetCore.Mvc;

namespace FoodDelivery.Api.Controllers;

/// <summary>
/// Запросы для работы с заказами.
/// </summary>
/// <param name="service">Сервис для работы с данными заказов.</param>
[ApiController]
[Route("api/orders")]
public class OrderController(OrderService service) : ControllerBase
{
    /// <summary>
    /// Возвращает список заказов.
    /// </summary>
    [HttpGet]
    public ActionResult<IReadOnlyList<OrderDto>> GetAll() => Ok(service.GetAll());

    /// <summary>
    /// Возвращает заказ по идентификатору <paramref name="id"/>.
    /// </summary>
    /// <param name="id">Идентификатор заказа.</param>
    [HttpGet("{id:int}")]
    public ActionResult<OrderDto> GetById(int id) => Ok(service.GetById(id));

    /// <summary>
    /// Создаёт заказ по данным <paramref name="dto"/>.
    /// </summary>
    /// <param name="dto">Данные для создания заказа.</param>
    [HttpPost]
    public ActionResult<OrderDto> Create(OrderDto dto)
    {
        var created = service.Create(dto);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    /// <summary>
    /// Изменяет заказ с идентификатором <paramref name="id"/> по данным <paramref name="dto"/>.
    /// </summary>
    /// <param name="id">Идентификатор заказа.</param>
    /// <param name="dto">Новые данные заказа.</param>
    [HttpPut("{id:int}")]
    public IActionResult Update(int id, OrderDto dto)
    {
        service.Update(id, dto);
        return NoContent();
    }

    /// <summary>
    /// Удаляет заказ с идентификатором <paramref name="id"/>.
    /// </summary>
    /// <param name="id">Идентификатор заказа.</param>
    [HttpDelete("{id:int}")]
    public IActionResult Delete(int id)
    {
        service.Delete(id);
        return NoContent();
    }
}
