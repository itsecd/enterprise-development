using AutoService.Application;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace AutoService.Api;

/// <summary>Общие HTTP-операции для отдельной записи и создания записи.</summary>
/// <typeparam name="TCreate">Данные новой записи.</typeparam>
/// <typeparam name="TUpdate">Данные обновления.</typeparam>
/// <typeparam name="TResponse">Представление записи.</typeparam>
/// <param name="service">Сервис приложения.</param>
/// <param name="getId">Извлекает идентификатор созданной записи.</param>
[ApiController]
public abstract class CrudController<TCreate, TUpdate, TResponse>(
    ICrudService<TCreate, TUpdate, TResponse> service, Func<TResponse, int> getId) : ControllerBase
    where TResponse : class
{
    /// <summary>Возвращает запись по идентификатору.</summary>
    [HttpGet("{id:int}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<TResponse>> GetById(int id, CancellationToken cancellationToken)
    {
        return await service.GetAsync(id, cancellationToken);
    }

    /// <summary>Создаёт запись.</summary>
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<TResponse>> Create([FromBody] TCreate input, CancellationToken cancellationToken)
    {
        var response = await service.CreateAsync(input, cancellationToken);

        return CreatedAtAction(nameof(GetById), new { id = getId(response) }, response);
    }

    /// <summary>Обновляет запись.</summary>
    [HttpPut("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Update(int id, [FromBody] TUpdate input, CancellationToken cancellationToken)
    {
        await service.UpdateAsync(id, input, cancellationToken);

        return NoContent();
    }

    /// <summary>Удаляет запись.</summary>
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
