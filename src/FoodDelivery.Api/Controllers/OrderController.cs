using FoodDelivery.Application;
using FoodDelivery.Contracts;
using Microsoft.AspNetCore.Mvc;

namespace FoodDelivery.Api.Controllers;

/// <summary>Запросы для работы с заказами.</summary>
[ApiController]
[Route("api/orders")]
public class OrderController(OrderService service) : ControllerBase
{
    /// <summary>Возвращает список.</summary>
    [HttpGet]
    public ActionResult<IReadOnlyList<OrderDto>> GetAll() => Ok(service.GetAll());

    /// <summary>Возвращает запись по идентификатору.</summary>
    /// <param name="id">Идентификатор записи.</param>
    [HttpGet("{id:int}")]
    public ActionResult<OrderDto> GetById(int id) => Ok(service.GetById(id));

    /// <summary>Создаёт запись.</summary>
    /// <param name="dto">Данные новой записи.</param>
    [HttpPost]
    public ActionResult<OrderDto> Create(OrderDto dto)
    {
        var created = service.Create(dto);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    /// <summary>Изменяет запись.</summary>
    /// <param name="id">Идентификатор записи.</param>
    /// <param name="dto">Новые данные записи.</param>
    [HttpPut("{id:int}")]
    public IActionResult Update(int id, OrderDto dto)
    {
        service.Update(id, dto);
        return NoContent();
    }

    /// <summary>Удаляет запись.</summary>
    /// <param name="id">Идентификатор записи.</param>
    [HttpDelete("{id:int}")]
    public IActionResult Delete(int id)
    {
        service.Delete(id);
        return NoContent();
    }
}
