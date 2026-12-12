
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
    /// <returns>Список всех залов.</returns>
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public ActionResult<IReadOnlyList<GymDto>> GetAll()
    {
        return Ok(gymService.GetAll());
    }

    /// <summary>
    /// Получить зал по идентификатору.
    /// </summary>
    /// <param name="id">Идентификатор зала.</param>
    /// <returns>Данные найденного зала.</returns>
    [HttpGet("{id:int}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public ActionResult<GymDto> GetById(int id)
    {
        var gym = gymService.GetById(id);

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
    /// <returns>Статус доступности зала.</returns>
    [HttpGet("{id:int}/availability")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public ActionResult<bool> GetAvailability(int id)
    {
        var availability = gymService.IsAvailable(id);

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
    /// <returns>Созданный зал.</returns>
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public ActionResult<GymDto> Create(CreateGymDto dto)
    {
        var gym = gymService.Create(dto);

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
    /// <returns>Результат обновления зала.</returns>
    [HttpPut("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public IActionResult Update(int id, CreateGymDto dto)
    {
        if (!gymService.Update(id, dto))
        {
            return NotFound();
        }

        return NoContent();
    }

    /// <summary>
    /// Удалить зал по идентификатору.
    /// </summary>
    /// <param name="id">Идентификатор удаляемого зала.</param>
    /// <returns>Результат удаления зала.</returns>
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public IActionResult Delete(int id)
    {
        gymService.Delete(id);

        return NoContent();
    }
}
