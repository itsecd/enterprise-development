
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
[Route("api/clients")]
public class ClientsController(ClientService service, ILogger<ClientsController> logger) : ControllerBase
{
    /// <summary>
    /// Получить всех клиентов.
    /// </summary>
    /// <returns>Список всех клиентов.</returns>
    [HttpGet]
    public ActionResult<IReadOnlyList<ClientDto>> GetAll()
    {
        return Ok(service.GetAll());
    }

    /// <summary>
    /// Получить клиентов с просроченными абонементами.
    /// </summary>
    /// <returns>Список клиентов с просроченными абонементами.</returns>
    [HttpGet("expired-subscriptions")]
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
    public ActionResult<ClientDto> Create(CreateClientDto dto)
    {
        try
        {
            var client = service.Create(dto);

            logger.LogInformation("Создан клиент с ID {Id}", client.Id);

            return CreatedAtAction(
                nameof(GetById),
                new { id = client.Id },
                client);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(ex.Message);
        }
    }

    /// <summary>
    /// Обновить данные клиента.
    /// </summary>
    /// <param name="id">Идентификатор обновляемого клиента.</param>
    /// <param name="dto">Новые данные клиента.</param>
    /// <returns>Результат обновления клиента.</returns>
    [HttpPut("{id:int}")]
    public IActionResult Update(int id, CreateClientDto dto)
    {
        try
        {
            if (!service.Update(id, dto))
            {
                return NotFound();
            }

            logger.LogInformation("Обновлён клиент с ID {Id}", id);

            return NoContent();
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(ex.Message);
        }
    }

    /// <summary>
    /// Удалить клиента.
    /// </summary>
    /// <param name="id">Идентификатор удаляемого клиента.</param>
    /// <returns>Результат удаления клиента.</returns>
    [HttpDelete("{id:int}")]
    public IActionResult Delete(int id)
    {
        try
        {
            if (service.Delete(id))
            {
                logger.LogInformation("Удалён клиент с ID {Id}", id);
            }

            return NoContent();
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(ex.Message);
        }
    }
}
