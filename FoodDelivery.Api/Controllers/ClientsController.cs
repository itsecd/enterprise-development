using FoodDelivery.Application.Contracts.Clients;
using Microsoft.AspNetCore.Mvc;

namespace FoodDelivery.Api.Controllers;

/// <summary>
/// Контроллер управления клиентами службы доставки.
/// </summary>
/// <param name="clientService">Сервис управления клиентами.</param>
/// <param name="logger">Логгер контроллера клиентов.</param>
[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class ClientsController(
    IClientService clientService,
    ILogger<ClientsController> logger) : ControllerBase
{
    /// <summary>
    /// Возвращает список всех клиентов.
    /// </summary>
    /// <returns>Коллекция клиентов.</returns>
    [HttpGet]
    [EndpointSummary("Получить всех клиентов")]
    [EndpointDescription("Возвращает список всех зарегистрированных клиентов службы доставки.")]
    [ProducesResponseType<IReadOnlyList<ClientDto>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<ClientDto>>> GetAll()
    {
        logger.LogInformation("Запрос на получение списка всех клиентов.");
        var clients = await clientService.GetAllAsync();
        logger.LogInformation("Возвращено клиентов: {Count}.", clients.Count);
        return Ok(clients);
    }

    /// <summary>
    /// Возвращает клиента по идентификатору.
    /// </summary>
    /// <param name="id">Идентификатор клиента.</param>
    /// <returns>Найденный клиент.</returns>
    [HttpGet("{id:int}")]
    [EndpointSummary("Получить клиента по ID")]
    [EndpointDescription("Возвращает данные клиента по его идентификатору.")]
    [ProducesResponseType<ClientDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ClientDto>> Get(int id)
    {
        logger.LogInformation("Запрос на получение клиента с ID {ClientId}.", id);
        var client = await clientService.GetAsync(id);
        return Ok(client);
    }

    /// <summary>
    /// Создаёт нового клиента.
    /// </summary>
    /// <param name="dto">Данные нового клиента.</param>
    /// <returns>Созданный клиент.</returns>
    [HttpPost]
    [EndpointSummary("Создать клиента")]
    [EndpointDescription("Регистрирует нового клиента службы доставки.")]
    [ProducesResponseType<ClientDto>(StatusCodes.Status201Created)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ClientDto>> Create([FromBody] ClientCreateUpdateDto dto)
    {
        logger.LogInformation("Запрос на создание клиента {FullName}.", dto.FullName);
        var created = await clientService.CreateAsync(dto);
        logger.LogInformation("Клиент с ID {ClientId} успешно создан.", created.Id);
        return CreatedAtAction(nameof(Get), new { id = created.Id }, created);
    }

    /// <summary>
    /// Обновляет данные существующего клиента.
    /// </summary>
    /// <param name="id">Идентификатор клиента.</param>
    /// <param name="dto">Обновлённые данные клиента.</param>
    /// <returns>Обновлённый клиент.</returns>
    [HttpPut("{id:int}")]
    [EndpointSummary("Обновить клиента")]
    [EndpointDescription("Обновляет контактные данные и адрес доставки клиента.")]
    [ProducesResponseType<ClientDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ClientDto>> Update(int id, [FromBody] ClientCreateUpdateDto dto)
    {
        logger.LogInformation("Запрос на обновление клиента с ID {ClientId}.", id);
        var updated = await clientService.UpdateAsync(id, dto);
        logger.LogInformation("Клиент с ID {ClientId} успешно обновлён.", id);
        return Ok(updated);
    }

    /// <summary>
    /// Удаляет клиента по идентификатору.
    /// </summary>
    /// <param name="id">Идентификатор удаляемого клиента.</param>
    /// <returns>Результат удаления без содержимого.</returns>
    [HttpDelete("{id:int}")]
    [EndpointSummary("Удалить клиента")]
    [EndpointDescription("Удаляет клиента, если у него нет оформленных заказов.")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Delete(int id)
    {
        logger.LogInformation("Запрос на удаление клиента с ID {ClientId}.", id);
        await clientService.DeleteAsync(id);
        logger.LogInformation("Клиент с ID {ClientId} успешно удалён.", id);
        return NoContent();
    }
}
