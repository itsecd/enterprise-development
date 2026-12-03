using FoodDelivery.Application.Contracts.Clients;
using Microsoft.AspNetCore.Mvc;

namespace FoodDelivery.Api.Controllers;

/// <summary>
/// Контроллер управления клиентами службы доставки.
/// </summary>
/// <param name="clientService">Сервис управления клиентами.</param>
[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class ClientsController(IClientService clientService) : ControllerBase
{
    /// <summary>
    /// Возвращает список всех клиентов.
    /// </summary>
    /// <returns>Коллекция клиентов.</returns>
    [HttpGet]
    [ProducesResponseType<IReadOnlyList<ClientDto>>(StatusCodes.Status200OK)]
    public ActionResult<IReadOnlyList<ClientDto>> GetAll()
    {
        return Ok(clientService.GetAll());
    }

    /// <summary>
    /// Возвращает клиента по идентификатору.
    /// </summary>
    /// <param name="id">Идентификатор клиента.</param>
    /// <returns>Найденный клиент.</returns>
    [HttpGet("{id:int}")]
    [ProducesResponseType<ClientDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public ActionResult<ClientDto> Get(int id)
    {
        return Ok(clientService.Get(id));
    }

    /// <summary>
    /// Создаёт нового клиента.
    /// </summary>
    /// <param name="dto">Данные нового клиента.</param>
    /// <returns>Созданный клиент.</returns>
    [HttpPost]
    [ProducesResponseType<ClientDto>(StatusCodes.Status201Created)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    public ActionResult<ClientDto> Create([FromBody] ClientCreateUpdateDto dto)
    {
        var created = clientService.Create(dto);
        return CreatedAtAction(nameof(Get), new { id = created.Id }, created);
    }

    /// <summary>
    /// Обновляет данные существующего клиента.
    /// </summary>
    /// <param name="id">Идентификатор клиента.</param>
    /// <param name="dto">Обновлённые данные клиента.</param>
    /// <returns>Обновлённый клиент.</returns>
    [HttpPut("{id:int}")]
    [ProducesResponseType<ClientDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public ActionResult<ClientDto> Update(int id, [FromBody] ClientCreateUpdateDto dto)
    {
        return Ok(clientService.Update(id, dto));
    }

    /// <summary>
    /// Удаляет клиента по идентификатору.
    /// </summary>
    /// <param name="id">Идентификатор удаляемого клиента.</param>
    /// <returns>Результат удаления без содержимого.</returns>
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public IActionResult Delete(int id)
    {
        clientService.Delete(id);
        return NoContent();
    }
}
