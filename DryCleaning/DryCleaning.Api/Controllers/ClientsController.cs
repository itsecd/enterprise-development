using Microsoft.AspNetCore.Mvc;
using DryCleaning.Infrastructure.Repositories;
using DryCleaning.Domain.Models;
using DryCleaning.Contracts.Dtos;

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
    public ActionResult<IEnumerable<ClientDto>> GetAll()
    {
        logger.LogInformation("Запрос всего списка объектов(клиентов)");
        var clients = repository.GetAll();
        var result = clients.Select(c => new ClientDto(c.Id, c.FullName, c.PhoneNumber));
        return Ok(result);
    }

    /// <summary>
    /// Получить клиента по Id
    /// </summary>
    /// <param name="id">Уникальный идентификатор клиента</param>
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(ClientDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public ActionResult<ClientDto> GetById(int id)
    {
        logger.LogInformation("Запрос конкретного объекта(клиента) из доступных");
        var client = repository.GetById(id);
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
    [HttpPost]
    [ProducesResponseType(typeof(ClientDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public ActionResult<ClientDto> Create([FromBody] CreateClientDto dto)
    {
        logger.LogInformation("Создание нового объекта(клиента)");
        var client = new Client
        {
            FullName = dto.FullName,
            PhoneNumber = dto.PhoneNumber
        };

        repository.Add(client);

        var result = new ClientDto(client.Id, client.FullName, client.PhoneNumber);
        return CreatedAtAction(nameof(GetById), new { id = client.Id }, result);
    }

    /// <summary>
    /// Обновить данные клиента
    /// </summary>
    /// <param name="id">Уникальный идентификатор клиента</param>
    /// <param name="dto">Обновленные данные клиента</param>
    [HttpPut("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public IActionResult Update(int id, [FromBody] UpdateClientDto dto)
    {
        logger.LogInformation("Обновление объекта(клиента)");
        var client = repository.GetById(id);
        if (client == null)
        {
            logger.LogWarning("Клиент с Id = {id} отсутствует", id);
            return NotFound(new { message = $"Клиент с Id = {id} не найден" });
        }

        client.FullName = dto.FullName;
        client.PhoneNumber = dto.PhoneNumber;

        repository.Update(client);
        return NoContent();
    }

    /// <summary>
    /// Удалить клиента
    /// </summary>
    /// <param name="id">Уникальный идентификатор клиента</param>
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public IActionResult Delete(int id)
    {
        logger.LogInformation("Удаление объекта(клиента)");
        var client = repository.GetById(id);
        if (client == null)
        {
            logger.LogWarning("Клиент с Id = {id} отсутствует", id);
            return NotFound(new { message = $"Клиент с Id = {id} не найден" });
        }

        repository.Delete(id);
        return NoContent();
    }
}
