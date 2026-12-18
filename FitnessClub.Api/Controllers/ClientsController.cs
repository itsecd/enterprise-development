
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
    /// <param name="cancellationToken">Токен отмены запроса.</param>
    /// <returns>Список всех клиентов.</returns>
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<ClientDto>>> GetAll(CancellationToken cancellationToken)
    {
        return Ok(await service.GetAllAsync(cancellationToken));
    }

    /// <summary>
    /// Получить клиентов с просроченными абонементами.
    /// </summary>
    /// <param name="cancellationToken">Токен отмены запроса.</param>
    /// <returns>Список клиентов с просроченными абонементами.</returns>
    [HttpGet("expired-subscriptions")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<ClientDto>>> GetExpiredSubscriptions(
        CancellationToken cancellationToken)
    {
        return Ok(await service.GetExpiredSubscriptionsAsync(cancellationToken));
    }

    /// <summary>
    /// Получить клиента по идентификатору.
    /// </summary>
    /// <param name="id">Идентификатор клиента.</param>
    /// <param name="cancellationToken">Токен отмены запроса.</param>
    /// <returns>Данные найденного клиента.</returns>
    [HttpGet("{id:int}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ClientDto>> GetById(int id, CancellationToken cancellationToken)
    {
        var client = await service.GetByIdAsync(id, cancellationToken);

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
    /// <param name="cancellationToken">Токен отмены запроса.</param>
    /// <returns>Созданный клиент.</returns>
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<ClientDto>> Create(CreateClientDto dto, CancellationToken cancellationToken)
    {
        var client = await service.CreateAsync(dto, cancellationToken);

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
    /// <param name="cancellationToken">Токен отмены запроса.</param>
    /// <returns>Результат обновления клиента.</returns>
    [HttpPut("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Update(int id, CreateClientDto dto, CancellationToken cancellationToken)
    {
        if (!await service.UpdateAsync(id, dto, cancellationToken))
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
    /// <param name="cancellationToken">Токен отмены запроса.</param>
    /// <returns>Результат удаления клиента.</returns>
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        if (await service.DeleteAsync(id, cancellationToken))
        {
            logger.LogInformation("Удалён клиент с ID {Id}", id);
        }

        return NoContent();
    }
}
