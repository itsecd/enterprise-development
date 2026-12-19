using FoodDelivery.Application;
using FoodDelivery.Contracts;
using Microsoft.AspNetCore.Mvc;

namespace FoodDelivery.Api.Controllers;

/// <summary>
/// Запросы для работы с позициями заказов.
/// </summary>
/// <param name="service">Сервис для работы с данными позиций заказов.</param>
[ApiController]
[Route("api/order-items")]
public class OrderItemController(IOrderItemService service) : ControllerBase
{
    /// <summary>
    /// Возвращает список позиций заказов.
    /// </summary>
    /// <param name="cancellationToken">Токен отмены HTTP-запроса.</param>
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<OrderItemDto>>> GetAll(CancellationToken cancellationToken)
        => Ok(await service.GetAllAsync(cancellationToken));

    /// <summary>
    /// Возвращает позицию заказа по идентификатору <paramref name="id"/>.
    /// </summary>
    /// <param name="id">Идентификатор позиции заказа.</param>
    /// <param name="cancellationToken">Токен отмены HTTP-запроса.</param>
    [HttpGet("{id:int}")]
    public async Task<ActionResult<OrderItemDto>> GetById(int id, CancellationToken cancellationToken)
        => Ok(await service.GetByIdAsync(id, cancellationToken));

    /// <summary>
    /// Создаёт позицию заказа по данным <paramref name="dto"/>.
    /// </summary>
    /// <param name="dto">Данные для создания позиции заказа.</param>
    /// <param name="cancellationToken">Токен отмены HTTP-запроса.</param>
    [HttpPost]
    public async Task<ActionResult<OrderItemDto>> Create(OrderItemCreateUpdateDto dto, CancellationToken cancellationToken)
    {
        var created = await service.CreateAsync(dto, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    /// <summary>
    /// Изменяет позицию заказа с идентификатором <paramref name="id"/> по данным <paramref name="dto"/>.
    /// </summary>
    /// <param name="id">Идентификатор позиции заказа.</param>
    /// <param name="dto">Новые данные позиции заказа.</param>
    /// <param name="cancellationToken">Токен отмены HTTP-запроса.</param>
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, OrderItemCreateUpdateDto dto, CancellationToken cancellationToken)
    {
        await service.UpdateAsync(id, dto, cancellationToken);
        return NoContent();
    }

    /// <summary>
    /// Удаляет позицию заказа с идентификатором <paramref name="id"/>.
    /// </summary>
    /// <param name="id">Идентификатор позиции заказа.</param>
    /// <param name="cancellationToken">Токен отмены HTTP-запроса.</param>
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        await service.DeleteAsync(id, cancellationToken);
        return NoContent();
    }
}
