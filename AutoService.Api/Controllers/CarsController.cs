using AutoService.Application;
using AutoService.Contracts;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace AutoService.Api.Controllers;

/// <summary>HTTP-операции для автомобилей автосервиса.</summary>
/// <param name="service">Сервис автомобилей.</param>
[ApiController]
[Route("api/cars")]
public sealed class CarsController(ICarService service) : ControllerBase
{
    /// <summary>Возвращает список автомобилей автосервиса.</summary>
    /// <param name="clientId">Идентификатор клиента для фильтрации автомобилей.</param>
    /// <param name="cancellationToken">Токен отмены HTTP-запроса.</param>
    [HttpGet]
    public Task<IReadOnlyList<CarResponse>> List([FromQuery] int? clientId, CancellationToken cancellationToken)
    {
        return clientId is { } id
            ? service.ListByClientAsync(id, cancellationToken)
            : service.ListAsync(cancellationToken);
    }

    /// <summary>Возвращает карточку автомобиля по идентификатору.</summary>
    /// <param name="id">Идентификатор автомобиля.</param>
    /// <param name="cancellationToken">Токен отмены HTTP-запроса.</param>
    [HttpGet("{id:int}")]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<CarResponse>> GetById(int id, CancellationToken cancellationToken)
    {
        return await service.GetAsync(id, cancellationToken);
    }

    /// <summary>Регистрирует автомобиль за указанным клиентом.</summary>
    /// <param name="input">Данные для регистрации автомобиля.</param>
    /// <param name="cancellationToken">Токен отмены HTTP-запроса.</param>
    [HttpPost]
    [ProducesResponseType<CarResponse>(StatusCodes.Status201Created)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<CarResponse>> Create(CreateCarInput input, CancellationToken cancellationToken)
    {
        var created = await service.CreateAsync(input, cancellationToken);

        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    /// <summary>Обновляет госномер, марку, модель и год выпуска автомобиля.</summary>
    /// <param name="id">Идентификатор автомобиля.</param>
    /// <param name="input">Новые данные автомобиля.</param>
    /// <param name="cancellationToken">Токен отмены HTTP-запроса.</param>
    [HttpPut("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Update(int id, UpdateCarInput input, CancellationToken cancellationToken)
    {
        await service.UpdateAsync(id, input, cancellationToken);

        return NoContent();
    }

    /// <summary>Удаляет автомобиль из каталога. Связанные заказы препятствуют удалению.</summary>
    /// <param name="id">Идентификатор автомобиля.</param>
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
