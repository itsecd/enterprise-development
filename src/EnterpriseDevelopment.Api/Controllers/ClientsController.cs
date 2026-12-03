using EnterpriseDevelopment.Application.Interfaces;
using EnterpriseDevelopment.Contracts.DTOs.Clients;
using Microsoft.AspNetCore.Mvc;

namespace EnterpriseDevelopment.Api.Controllers;

/// <summary>
/// Контроллер для управления клиентами
/// </summary>
[ApiController]
[Route("clients")]
public class ClientsController(
    IClientService service,
    ILogger<ClientsController> logger) : ControllerBase
{
    /// <summary>
    /// Получает всех клиентов
    /// </summary>
    /// <returns>Список клиентов</returns>
    [HttpGet]
    public async Task<ActionResult<IEnumerable<ClientDto>>> GetAll()
    {
        logger.LogInformation("Запрошен список клиентов");

        var clients = await service.GetAllAsync(HttpContext.RequestAborted);

        return Ok(clients);
    }

    /// <summary>
    /// Получает клиента по идентификатору
    /// </summary>
    /// <param name="id">Идентификатор клиента</param>
    /// <returns>Данные клиента</returns>
    [HttpGet("{id:int}")]
    public async Task<ActionResult<ClientDto>> GetById(int id)
    {
        logger.LogInformation("Запрошен клиент с ID {ClientId}", id);

        var client = await service.GetByIdAsync(id, HttpContext.RequestAborted);

        if (client is null)
        {
            logger.LogWarning("Клиент с ID {ClientId} не найден", id);
            return NotFound();
        }

        return Ok(client);
    }

    /// <summary>
    /// Создаёт клиента
    /// </summary>
    /// <param name="dto">Данные нового клиента</param>
    /// <returns>Данные созданного клиента</returns>
    [HttpPost]
    public async Task<ActionResult<ClientDto>> Create(CreateClientDto dto)
    {
        var client = await service.CreateAsync(dto, HttpContext.RequestAborted);

        logger.LogInformation(
            "Создан клиент с ID {ClientId}", client.Id);

        return CreatedAtAction(
            nameof(GetById),
            new { id = client.Id },
            client);
    }

    /// <summary>
    /// Обновляет клиента
    /// </summary>
    /// <param name="id">Идентификатор клиента</param>
    /// <param name="dto">Новые данные клиента</param>
    /// <returns>Результат обновления</returns>
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, UpdateClientDto dto)
    {
        if (!await service.UpdateAsync(id, dto, HttpContext.RequestAborted))
        {
            logger.LogWarning(
                "Клиент с ID {ClientId} не найден", id);

            return NotFound();
        }

        logger.LogInformation(
            "Обновлён клиент с ID {ClientId}", id);

        return NoContent();
    }

    /// <summary>
    /// Удаляет клиента
    /// </summary>
    /// <param name="id">Идентификатор клиента</param>
    /// <returns>Результат удаления</returns>
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        if (!await service.DeleteAsync(id, HttpContext.RequestAborted))
        {
            var client = await service.GetByIdAsync(id, HttpContext.RequestAborted);

            if (client is null)
            {
                logger.LogWarning(
                    "Клиент с ID {ClientId} не найден", id);

                return NotFound();
            }

            logger.LogWarning(
                "Нельзя удалить клиента с ID {ClientId}, поскольку у него есть заказы",
                id);

            return Conflict("Нельзя удалить клиента, у которого есть заказы");
        }

        logger.LogInformation(
            "Удалён клиент с ID {ClientId}", id);

        return NoContent();
    }
}
