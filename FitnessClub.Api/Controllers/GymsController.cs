
using FitnessClub.Contracts.Dtos.Gyms;
using FitnessClub.Application.Services;
using Microsoft.AspNetCore.Mvc;

namespace FitnessClub.Api.Controllers;

/// <summary>
/// Контроллер для управления залами фитнес-клуба и проверки их доступности для занятий.
/// </summary>
/// <param name="gymService">Сервис для работы с залами фитнес-клуба</param>
[ApiController]
[ProducesResponseType(StatusCodes.Status500InternalServerError)]
[Route("api/gyms")]
public class GymsController(IGymService gymService) : ControllerBase
{
    /// <summary>
    /// Получить все залы.
    /// </summary>
    /// <param name="cancellationToken">Токен отмены запроса.</param>
    /// <returns>Список всех залов.</returns>
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<GymDto>>> GetAll(CancellationToken cancellationToken)
    {
        return Ok(await gymService.GetAllAsync(cancellationToken));
    }

    /// <summary>
    /// Получить зал по идентификатору.
    /// </summary>
    /// <param name="id">Идентификатор зала.</param>
    /// <param name="cancellationToken">Токен отмены запроса.</param>
    /// <returns>Данные найденного зала.</returns>
    [HttpGet("{id:int}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<GymDto>> GetById(int id, CancellationToken cancellationToken)
    {
        var gym = await gymService.GetByIdAsync(id, cancellationToken);

        if (gym is null)
        {
            return NotFound();
        }

        return Ok(gym);
    }

    /// <summary>
    /// Проверить доступность зала в текущий момент.
    /// </summary>
    /// <param name="id">Идентификатор проверяемого зала.</param>
    /// <param name="cancellationToken">Токен отмены запроса.</param>
    /// <returns>Статус доступности зала.</returns>
    [HttpGet("{id:int}/availability")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<bool>> GetAvailability(int id, CancellationToken cancellationToken)
    {
        var availability = await gymService.IsAvailableAsync(id, cancellationToken);

        if (availability is null)
        {
            return NotFound();
        }

        return Ok(availability.Value);
    }

    /// <summary>
    /// Создать новый зал.
    /// </summary>
    /// <param name="dto">Данные для создания зала.</param>
    /// <param name="cancellationToken">Токен отмены запроса.</param>
    /// <returns>Созданный зал.</returns>
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<GymDto>> Create(CreateGymDto dto, CancellationToken cancellationToken)
    {
        var gym = await gymService.CreateAsync(dto, cancellationToken);

        return CreatedAtAction(
            nameof(GetById),
            new { id = gym.Id },
            gym);
    }

    /// <summary>
    /// Изменить данные зала по идентификатору.
    /// </summary>
    /// <param name="id">Идентификатор изменяемого зала.</param>
    /// <param name="dto">Новые данные зала.</param>
    /// <param name="cancellationToken">Токен отмены запроса.</param>
    /// <returns>Результат обновления зала.</returns>
    [HttpPut("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Update(int id, CreateGymDto dto, CancellationToken cancellationToken)
    {
        if (!await gymService.UpdateAsync(id, dto, cancellationToken))
        {
            return NotFound();
        }

        return NoContent();
    }

    /// <summary>
    /// Удалить зал по идентификатору.
    /// </summary>
    /// <param name="id">Идентификатор удаляемого зала.</param>
    /// <param name="cancellationToken">Токен отмены запроса.</param>
    /// <returns>Результат удаления зала.</returns>
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        await gymService.DeleteAsync(id, cancellationToken);

        return NoContent();
    }
}
