
using FitnessClub.Contracts.Dtos.Clients;
using FitnessClub.Application.Services;
using Microsoft.AspNetCore.Mvc;

namespace FitnessClub.Api.Controllers;

/// <summary>
/// Контроллер для управления клиентами фитнес-клуба.
/// </summary>
/// <param name="service">Сервис для работы с клиентами.</param>
/// <param name="logger">Сервис для записи событий.</param>
[ApiController]
[ProducesResponseType(StatusCodes.Status500InternalServerError)]
[Route("api/clients")]
public class ClientsController(IClientService service, ILogger<ClientsController> logger) : ControllerBase
{
    /// <summary>
    /// Получить всех клиентов.
    /// </summary>
    /// <returns>Список всех клиентов.</returns>
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public ActionResult<IReadOnlyList<ClientDto>> GetAll()
    {
        return Ok(service.GetAll());
    }

    /// <summary>
    /// Получить клиентов с просроченными абонементами.
    /// </summary>
    /// <returns>Список клиентов с просроченными абонементами.</returns>
    [HttpGet("expired-subscriptions")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public ActionResult<IReadOnlyList<ClientDto>> GetExpiredSubscriptions()
    {
        return Ok(service.GetExpiredSubscriptions());
    }

    /// <summary>
    /// Получить клиента по идентификатору.
    /// </summary>
    /// <param name="id">Идентификатор клиента.</param>
    /// <returns>Данные найденного клиента.</returns>
    [HttpGet("{id:int}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public ActionResult<ClientDto> GetById(int id)
    {
        var client = service.GetById(id);

        if (client is null)
        {
            return NotFound();
        }

        return Ok(client);
    }

    /// <summary>
    /// Создать нового клиента.
    /// </summary>
    /// <param name="dto">Данные для создания клиента.</param>
    /// <returns>Созданный клиент.</returns>
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public ActionResult<ClientDto> Create(CreateClientDto dto)
    {
        var client = service.Create(dto);

        logger.LogInformation("Создан клиент с ID {Id}", client.Id);

        return CreatedAtAction(
            nameof(GetById),
            new { id = client.Id },
            client);
    }

    /// <summary>
    /// Обновить данные клиента.
    /// </summary>
    /// <param name="id">Идентификатор обновляемого клиента.</param>
    /// <param name="dto">Новые данные клиента.</param>
    /// <returns>Результат обновления клиента.</returns>
    [HttpPut("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public IActionResult Update(int id, CreateClientDto dto)
    {
        if (!service.Update(id, dto))
        {
            return NotFound();
        }

        logger.LogInformation("Обновлён клиент с ID {Id}", id);

        return NoContent();
    }

    /// <summary>
    /// Удалить клиента.
    /// </summary>
    /// <param name="id">Идентификатор удаляемого клиента.</param>
    /// <returns>Результат удаления клиента.</returns>
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public IActionResult Delete(int id)
    {
        if (service.Delete(id))
        {
            logger.LogInformation("Удалён клиент с ID {Id}", id);
        }

        return NoContent();
    }
}
