using AutoService.Application;
using AutoService.Contracts;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace AutoService.Api.Controllers;

/// <summary>HTTP-операции для заказов автосервиса.</summary>
/// <param name="service">Сервис заказов.</param>
[ApiController]
[Route("api/orders")]
public sealed class OrdersController(IOrderService service) : ControllerBase
{
    /// <summary>Возвращает список заказов автосервиса.</summary>
    [HttpGet]
    public Task<IReadOnlyList<OrderResponse>> List(CancellationToken cancellationToken)
    {
        return service.ListAsync(cancellationToken);
    }

    /// <summary>Возвращает карточку заказа по идентификатору.</summary>
    /// <param name="id">Идентификатор заказа.</param>
    /// <param name="cancellationToken">Токен отмены HTTP-запроса.</param>
    [HttpGet("{id:int}")]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<OrderResponse>> GetById(int id, CancellationToken cancellationToken)
    {
        return await service.GetAsync(id, cancellationToken);
    }

    /// <summary>Оформляет заказ на автомобиль клиента с назначенным механиком и перечнем работ.</summary>
    /// <param name="input">Данные для регистрации заказа.</param>
    /// <param name="cancellationToken">Токен отмены HTTP-запроса.</param>
    [HttpPost]
    [ProducesResponseType<OrderResponse>(StatusCodes.Status201Created)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<OrderResponse>> Create(OrderInput input, CancellationToken cancellationToken)
    {
        var created = await service.CreateAsync(input, cancellationToken);

        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    /// <summary>Обновляет участников, перечень работ и даты приёма и выдачи автомобиля.</summary>
    /// <param name="id">Идентификатор заказа.</param>
    /// <param name="input">Новые данные заказа.</param>
    /// <param name="cancellationToken">Токен отмены HTTP-запроса.</param>
    [HttpPut("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Update(int id, OrderInput input, CancellationToken cancellationToken)
    {
        await service.UpdateAsync(id, input, cancellationToken);

        return NoContent();
    }

    /// <summary>Обновляет даты приёма и выдачи автомобиля по заказу.</summary>
    /// <param name="id">Идентификатор заказа.</param>
    /// <param name="input">Новые даты приёма и выдачи автомобиля.</param>
    /// <param name="cancellationToken">Токен отмены HTTP-запроса.</param>
    [HttpPatch("{id:int}/dates")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> UpdateDates(int id, OrderDatesInput input, CancellationToken cancellationToken)
    {
        await service.UpdateDatesAsync(id, input, cancellationToken);

        return NoContent();
    }

    /// <summary>Удаляет заказ и его связи с видами работ.</summary>
    /// <param name="id">Идентификатор заказа.</param>
    /// <param name="cancellationToken">Токен отмены HTTP-запроса.</param>
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        await service.DeleteAsync(id, cancellationToken);

        return NoContent();
    }
}
