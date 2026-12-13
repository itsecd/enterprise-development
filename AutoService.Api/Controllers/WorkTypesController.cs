using AutoService.Application;
using AutoService.Contracts;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace AutoService.Api.Controllers;

/// <summary>HTTP-операции для видов работ автосервиса.</summary>
/// <param name="service">Сервис видов работ.</param>
[ApiController]
[Route("api/work-types")]
public sealed class WorkTypesController(IWorkTypeService service) : ControllerBase
{
    /// <summary>Возвращает список видов работ автосервиса.</summary>
    [HttpGet]
    public Task<IReadOnlyList<WorkTypeResponse>> List(CancellationToken cancellationToken)
    {
        return service.ListAsync(cancellationToken);
    }

    /// <summary>Возвращает карточку вида работ по идентификатору.</summary>
    /// <param name="id">Идентификатор вида работ.</param>
    /// <param name="cancellationToken">Токен отмены HTTP-запроса.</param>
    [HttpGet("{id:int}")]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<WorkTypeResponse>> GetById(int id, CancellationToken cancellationToken)
    {
        return await service.GetAsync(id, cancellationToken);
    }

    /// <summary>Добавляет вид работ, его категорию, стоимость и продолжительность.</summary>
    /// <param name="input">Данные для регистрации вида работ.</param>
    /// <param name="cancellationToken">Токен отмены HTTP-запроса.</param>
    [HttpPost]
    [ProducesResponseType<WorkTypeResponse>(StatusCodes.Status201Created)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<WorkTypeResponse>> Create(WorkTypeInput input, CancellationToken cancellationToken)
    {
        var created = await service.CreateAsync(input, cancellationToken);

        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    /// <summary>Обновляет название, категорию, стоимость и продолжительность вида работ.</summary>
    /// <param name="id">Идентификатор вида работ.</param>
    /// <param name="input">Новые данные вида работ.</param>
    /// <param name="cancellationToken">Токен отмены HTTP-запроса.</param>
    [HttpPut("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Update(int id, WorkTypeInput input, CancellationToken cancellationToken)
    {
        await service.UpdateAsync(id, input, cancellationToken);

        return NoContent();
    }

    /// <summary>Удаляет вид работ из каталога. Связанные заказы препятствуют удалению.</summary>
    /// <param name="id">Идентификатор вида работ.</param>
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
