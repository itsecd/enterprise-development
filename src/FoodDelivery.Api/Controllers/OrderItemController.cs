using FoodDelivery.Application;
using FoodDelivery.Contracts;
using Microsoft.AspNetCore.Mvc;

namespace FoodDelivery.Api.Controllers;

/// <summary>
/// Запросы для работы с позициями заказов.
/// </summary>
/// <param name="service">Сервис для работы с данными позиций заказов.</param>
[ApiController]
[Route("api/order-items")]
public class OrderItemController(OrderItemService service) : ControllerBase
{
    /// <summary>
    /// Возвращает список позиций заказов.
    /// </summary>
    [HttpGet]
    public ActionResult<IReadOnlyList<OrderItemDto>> GetAll() => Ok(service.GetAll());

    /// <summary>
    /// Возвращает позицию заказа по идентификатору <paramref name="id"/>.
    /// </summary>
    /// <param name="id">Идентификатор позиции заказа.</param>
    [HttpGet("{id:int}")]
    public ActionResult<OrderItemDto> GetById(int id) => Ok(service.GetById(id));

    /// <summary>
    /// Создаёт позицию заказа по данным <paramref name="dto"/>.
    /// </summary>
    /// <param name="dto">Данные для создания позиции заказа.</param>
    [HttpPost]
    public ActionResult<OrderItemDto> Create(OrderItemDto dto)
    {
        var created = service.Create(dto);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    /// <summary>
    /// Изменяет позицию заказа с идентификатором <paramref name="id"/> по данным <paramref name="dto"/>.
    /// </summary>
    /// <param name="id">Идентификатор позиции заказа.</param>
    /// <param name="dto">Новые данные позиции заказа.</param>
    [HttpPut("{id:int}")]
    public IActionResult Update(int id, OrderItemDto dto)
    {
        service.Update(id, dto);
        return NoContent();
    }

    /// <summary>
    /// Удаляет позицию заказа с идентификатором <paramref name="id"/>.
    /// </summary>
    /// <param name="id">Идентификатор позиции заказа.</param>
    [HttpDelete("{id:int}")]
    public IActionResult Delete(int id)
    {
        service.Delete(id);
        return NoContent();
    }
}
