using FoodDelivery.Application;
using FoodDelivery.Contracts;
using Microsoft.AspNetCore.Mvc;

namespace FoodDelivery.Api.Controllers;

/// <summary>
/// Запросы для работы с клиентами.
/// </summary>
/// <param name="service">Сервис для работы с данными клиентов.</param>
[ApiController]
[Route("api/clients")]
public class ClientController(ClientService service) : ControllerBase
{
    /// <summary>
    /// Возвращает список клиентов.
    /// </summary>
    [HttpGet]
    public ActionResult<IReadOnlyList<ClientDto>> GetAll() => Ok(service.GetAll());

    /// <summary>
    /// Возвращает клиента по идентификатору <paramref name="id"/>.
    /// </summary>
    /// <param name="id">Идентификатор клиента.</param>
    [HttpGet("{id:int}")]
    public ActionResult<ClientDto> GetById(int id) => Ok(service.GetById(id));

    /// <summary>
    /// Создаёт клиента по данным <paramref name="dto"/>.
    /// </summary>
    /// <param name="dto">Данные для создания клиента.</param>
    [HttpPost]
    public ActionResult<ClientDto> Create(ClientDto dto)
    {
        var created = service.Create(dto);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    /// <summary>
    /// Изменяет клиента с идентификатором <paramref name="id"/> по данным <paramref name="dto"/>.
    /// </summary>
    /// <param name="id">Идентификатор клиента.</param>
    /// <param name="dto">Новые данные клиента.</param>
    [HttpPut("{id:int}")]
    public IActionResult Update(int id, ClientDto dto)
    {
        service.Update(id, dto);
        return NoContent();
    }

    /// <summary>
    /// Удаляет клиента с идентификатором <paramref name="id"/>.
    /// </summary>
    /// <param name="id">Идентификатор клиента.</param>
    [HttpDelete("{id:int}")]
    public IActionResult Delete(int id)
    {
        service.Delete(id);
        return NoContent();
    }
}
