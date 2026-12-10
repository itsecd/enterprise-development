using DryCleaning.Contracts.Dtos;
using DryCleaning.Domain.Models;
using DryCleaning.Infrastructure.Repositories;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DryCleaning.Api.Controllers;

/// <summary>
/// Клиентский контроллер
/// </summary>
/// <param name="repository">Репозиторий клиентов</param>
/// <param name="logger">Логгер клиентского контроллера</param>
[ApiController]
[Route("api/[controller]")]
public class ClientsController(IClientRepository repository, ILogger<ClientsController> logger) : ControllerBase
{
    /// <summary>
    /// Получить список всех клиентов
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<ClientDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<ClientDto>>> GetAll(CancellationToken ct)
    {
        logger.LogInformation("Запрос всего списка объектов(клиентов)");
        var clients = await repository.GetAllAsync(ct);
        var result = clients.Select(c => new ClientDto(c.Id, c.FullName, c.PhoneNumber));
        return Ok(result);
    }

    /// <summary>
    /// Получить клиента по Id
    /// </summary>
    /// <param name="id">Уникальный идентификатор клиента</param>
    /// <param name="ct">Токен отмены</param>
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(ClientDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ClientDto>> GetById(int id, CancellationToken ct)
    {
        logger.LogInformation("Запрос конкретного объекта(клиента) из доступных");
        var client = await repository.GetByIdAsync(id, ct);
        if (client == null)
        {
            logger.LogWarning("Клиент с Id = {id} отсутствует", id);
            return NotFound(new { message = $"Клиент с Id = {id} не найден" });
        }

        var result = new ClientDto(client.Id, client.FullName, client.PhoneNumber);
        return Ok(result);
    }

    /// <summary>
    /// Создать нового клиента
    /// </summary>
    /// <param name="dto">Данные для создания клиента</param>
    /// <param name="ct">Токен отмены</param>
    [HttpPost]
    [ProducesResponseType(typeof(ClientDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ClientDto>> Create([FromBody] CreateClientDto dto, CancellationToken ct)
    {
        logger.LogInformation("Создание нового объекта(клиента)");
        var client = new Client
        {
            FullName = dto.FullName,
            PhoneNumber = dto.PhoneNumber
        };

        await repository.AddAsync(client, ct);

        var result = new ClientDto(client.Id, client.FullName, client.PhoneNumber);
        return CreatedAtAction(nameof(GetById), new { id = client.Id }, result);
    }

    /// <summary>
    /// Обновить данные клиента
    /// </summary>
    /// <param name="id">Уникальный идентификатор клиента</param>
    /// <param name="dto">Обновленные данные клиента</param>
    /// <param name="ct">Токен отмены</param>
    [HttpPut("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateClientDto dto, CancellationToken ct)
    {
        logger.LogInformation("Обновление объекта(клиента)");
        var client = await repository.GetByIdAsync(id, ct);
        if (client == null)
        {
            logger.LogWarning("Клиент с Id = {id} отсутствует", id);
            return NotFound(new { message = $"Клиент с Id = {id} не найден" });
        }

        client.FullName = dto.FullName;
        client.PhoneNumber = dto.PhoneNumber;

        await repository.UpdateAsync(client, ct);
        return NoContent();
    }

    /// <summary>
    /// Удалить клиента
    /// </summary>
    /// <param name="id">Уникальный идентификатор клиента</param>
    /// <param name="ct">Токен отмены</param>
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        logger.LogInformation("Удаление объекта(клиента)");
        var client = await repository.GetByIdAsync(id, ct);
        if (client == null)
        {
            logger.LogWarning("Клиент с Id = {id} отсутствует", id);
            return NotFound(new { message = $"Клиент с Id = {id} не найден" });
        }

        try
        {
            await repository.DeleteAsync(id, ct);
            return NoContent();
        }
        catch (DbUpdateException)
        {
            logger.LogWarning("Невозможно удалить клиента с Id = {id}, так как у него есть заказы", id);
            return Conflict(new { message = $"Невозможно удалить клиента с Id = {id}, так как у него есть заказы" });
        }
    }
}
