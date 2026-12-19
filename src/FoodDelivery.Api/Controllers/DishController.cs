using FoodDelivery.Application;
using FoodDelivery.Contracts;
using Microsoft.AspNetCore.Mvc;

namespace FoodDelivery.Api.Controllers;

/// <summary>
/// Запросы для работы с блюдами.
/// </summary>
/// <param name="service">Сервис для работы с данными блюд.</param>
[ApiController]
[Route("api/dishes")]
public class DishController(IDishService service) : ControllerBase
{
    /// <summary>
    /// Возвращает список блюд.
    /// </summary>
    /// <param name="cancellationToken">Токен отмены HTTP-запроса.</param>
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<DishDto>>> GetAll(CancellationToken cancellationToken)
        => Ok(await service.GetAllAsync(cancellationToken));

    /// <summary>
    /// Возвращает блюдо по идентификатору <paramref name="id"/>.
    /// </summary>
    /// <param name="id">Идентификатор блюда.</param>
    /// <param name="cancellationToken">Токен отмены HTTP-запроса.</param>
    [HttpGet("{id:int}")]
    public async Task<ActionResult<DishDto>> GetById(int id, CancellationToken cancellationToken)
        => Ok(await service.GetByIdAsync(id, cancellationToken));

    /// <summary>
    /// Создаёт блюдо по данным <paramref name="dto"/>.
    /// </summary>
    /// <param name="dto">Данные для создания блюда.</param>
    /// <param name="cancellationToken">Токен отмены HTTP-запроса.</param>
    [HttpPost]
    public async Task<ActionResult<DishDto>> Create(DishCreateUpdateDto dto, CancellationToken cancellationToken)
    {
        var created = await service.CreateAsync(dto, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    /// <summary>
    /// Изменяет блюдо с идентификатором <paramref name="id"/> по данным <paramref name="dto"/>.
    /// </summary>
    /// <param name="id">Идентификатор блюда.</param>
    /// <param name="dto">Новые данные блюда.</param>
    /// <param name="cancellationToken">Токен отмены HTTP-запроса.</param>
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, DishCreateUpdateDto dto, CancellationToken cancellationToken)
    {
        await service.UpdateAsync(id, dto, cancellationToken);
        return NoContent();
    }

    /// <summary>
    /// Удаляет блюдо с идентификатором <paramref name="id"/>.
    /// </summary>
    /// <param name="id">Идентификатор блюда.</param>
    /// <param name="cancellationToken">Токен отмены HTTP-запроса.</param>
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        await service.DeleteAsync(id, cancellationToken);
        return NoContent();
    }
}
