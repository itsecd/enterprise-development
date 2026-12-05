using DryCleaning.Contracts.Dto;
using DryCleaning.Contracts.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace DryCleaning.Api.Controllers;

/// <summary>Операции API для клиентов.</summary>
[ApiController]
[ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
[Route("api/[controller]")]
public class ClientsController(IClientService service) : ControllerBase
{
    /// <summary>Возвращает список клиентов.</summary>
    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<ClientDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<ClientDto>>> GetAll() => Ok(await service.GetAllAsync());

    /// <summary>Возвращает клиента по идентификатору.</summary>
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(ClientDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ClientDto>> GetById(int id)
    {
        var client = await service.GetByIdAsync(id);
        return client is null ? NotFound() : Ok(client);
    }

    /// <summary>Возвращает до пяти клиентов с наибольшим количеством сданных изделий за период.</summary>
    [HttpGet("top")]
    [ProducesResponseType(typeof(IReadOnlyList<TopClientDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<IReadOnlyList<TopClientDto>>> GetTopClients([FromQuery] DateTime start, [FromQuery] DateTime end) =>
        Ok(await service.GetTopClientsAsync(start, end));

    /// <summary>Возвращает клиента с наибольшей суммой по выданным заказам.</summary>
    [HttpGet("top-spender")]
    [ProducesResponseType(typeof(TopSpenderDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<TopSpenderDto>> GetTopSpender()
    {
        var c = await service.GetTopSpenderAsync();
        return c is null ? NotFound() : Ok(c);
    }

    /// <summary>Возвращает максимальную длительность обработки и клиентов с такими заказами.</summary>
    [HttpGet("longest-processing")]
    [ProducesResponseType(typeof(LongestProcessingDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<LongestProcessingDto>> GetLongestProcessing()
    {
        var r = await service.GetLongestProcessingOrderAsync();
        return r is null ? NotFound() : Ok(r);
    }

    /// <summary>Создаёт клиента.</summary>
    [HttpPost]
    [ProducesResponseType(typeof(ClientDto), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status415UnsupportedMediaType)]
    public async Task<ActionResult<ClientDto>> Create(ClientEditDto request)
    {
        var c = await service.AddAsync(request);
        return CreatedAtAction(nameof(GetById), new { id = c.ClientId }, c);
    }

    /// <summary>Обновляет данные клиента.</summary>
    [HttpPut("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status415UnsupportedMediaType)]
    public async Task<IActionResult> Update(int id, ClientEditDto request) =>
        await service.UpdateAsync(id, request) ? NoContent() : NotFound();

    /// <summary>Удаляет клиента.</summary>
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Delete(int id) =>
        await service.DeleteAsync(id) ? NoContent() : NotFound();
}
