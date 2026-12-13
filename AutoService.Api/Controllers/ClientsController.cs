using AutoService.Application;
using AutoService.Contracts;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace AutoService.Api.Controllers;

/// <summary>HTTP-операции для клиентов автосервиса.</summary>
/// <param name="service">Сервис клиентов.</param>
[ApiController]
[Route("api/clients")]
public sealed class ClientsController(IClientService service) : ControllerBase
{
    /// <summary>Возвращает список клиентов автосервиса.</summary>
    [HttpGet]
    public Task<IReadOnlyList<ClientResponse>> List(CancellationToken cancellationToken)
    {
        return service.ListAsync(cancellationToken);
    }

    /// <summary>Возвращает карточку клиента по идентификатору.</summary>
    /// <param name="id">Идентификатор клиента.</param>
    /// <param name="cancellationToken">Токен отмены HTTP-запроса.</param>
    [HttpGet("{id:int}")]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ClientResponse>> GetById(int id, CancellationToken cancellationToken)
    {
        return await service.GetAsync(id, cancellationToken);
    }

    /// <summary>Регистрирует клиента по ФИО и контактному телефону.</summary>
    /// <param name="input">Данные для регистрации клиента.</param>
    /// <param name="cancellationToken">Токен отмены HTTP-запроса.</param>
    [HttpPost]
    [ProducesResponseType<ClientResponse>(StatusCodes.Status201Created)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<ClientResponse>> Create(ClientInput input, CancellationToken cancellationToken)
    {
        var created = await service.CreateAsync(input, cancellationToken);

        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    /// <summary>Обновляет ФИО и контактный телефон клиента.</summary>
    /// <param name="id">Идентификатор клиента.</param>
    /// <param name="input">Новые данные клиента.</param>
    /// <param name="cancellationToken">Токен отмены HTTP-запроса.</param>
    [HttpPut("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Update(int id, ClientInput input, CancellationToken cancellationToken)
    {
        await service.UpdateAsync(id, input, cancellationToken);

        return NoContent();
    }

    /// <summary>Удаляет карточку клиента. Связанные автомобили и заказы препятствуют удалению.</summary>
    /// <param name="id">Идентификатор клиента.</param>
    /// <param name="cancellationToken">Токен отмены HTTP-запроса.</param>
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        await service.DeleteAsync(id, cancellationToken);

        return NoContent();
    }
}
