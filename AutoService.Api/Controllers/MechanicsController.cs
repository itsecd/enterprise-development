using AutoService.Application;
using AutoService.Contracts;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace AutoService.Api.Controllers;

/// <summary>HTTP-операции для механиков автосервиса.</summary>
/// <param name="service">Сервис механиков.</param>
[ApiController]
[Route("api/mechanics")]
public sealed class MechanicsController(IMechanicService service) : ControllerBase
{
    /// <summary>Возвращает список механиков автосервиса.</summary>
    [HttpGet]
    public Task<IReadOnlyList<MechanicResponse>> List(CancellationToken cancellationToken)
    {
        return service.ListAsync(cancellationToken);
    }

    /// <summary>Возвращает карточку механика по идентификатору.</summary>
    /// <param name="id">Идентификатор механика.</param>
    /// <param name="cancellationToken">Токен отмены HTTP-запроса.</param>
    [HttpGet("{id:int}")]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<MechanicResponse>> GetById(int id, CancellationToken cancellationToken)
    {
        return await service.GetAsync(id, cancellationToken);
    }

    /// <summary>Добавляет механика с паспортными данными, специализацией и стажем.</summary>
    /// <param name="input">Данные для регистрации механика.</param>
    /// <param name="cancellationToken">Токен отмены HTTP-запроса.</param>
    [HttpPost]
    [ProducesResponseType<MechanicResponse>(StatusCodes.Status201Created)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<MechanicResponse>> Create(MechanicInput input, CancellationToken cancellationToken)
    {
        var created = await service.CreateAsync(input, cancellationToken);

        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    /// <summary>Обновляет ФИО, паспортные данные, специализацию и стаж механика.</summary>
    /// <param name="id">Идентификатор механика.</param>
    /// <param name="input">Новые данные механика.</param>
    /// <param name="cancellationToken">Токен отмены HTTP-запроса.</param>
    [HttpPut("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Update(int id, MechanicInput input, CancellationToken cancellationToken)
    {
        await service.UpdateAsync(id, input, cancellationToken);

        return NoContent();
    }

    /// <summary>Удаляет механика из справочника. Связанные заказы препятствуют удалению.</summary>
    /// <param name="id">Идентификатор механика.</param>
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
