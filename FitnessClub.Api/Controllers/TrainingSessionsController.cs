
using FitnessClub.Contracts.Dtos.TrainingSessions;
using FitnessClub.Application.Services;
using Microsoft.AspNetCore.Mvc;

namespace FitnessClub.Api.Controllers;

/// <summary>
/// Контроллер для работы с записями на занятия.
/// </summary>
/// <param name="service">Сервис для работы с записями на занятия.</param>
[ApiController]
[ProducesResponseType(StatusCodes.Status500InternalServerError)]
[Route("api/training-sessions")]
public class TrainingSessionsController(ITrainingSessionService service) : ControllerBase
{
    /// <summary>
    /// Получить все записи на занятия.
    /// </summary>
    /// <returns>Список всех записей на занятия.</returns>
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public ActionResult<IReadOnlyList<TrainingSessionDto>> GetAll()
    {
        return Ok(service.GetAll());
    }

    /// <summary>
    /// Получить занятия за текущий месяц в выбранном зале.
    /// </summary>
    /// <param name="gymId">Идентификатор зала.</param>
    /// <returns>Список занятий за текущий месяц.</returns>
    [HttpGet("current-month")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public ActionResult<IReadOnlyList<TrainingSessionDto>> GetCurrentMonth([FromQuery] int gymId)
    {
        if (gymId <= 0)
        {
            return BadRequest("Некорректный ID зала.");
        }

        var sessions = service.GetCurrentMonthByGym(gymId);

        if (sessions is null)
        {
            return NotFound("Зал с указанным ID не найден.");
        }

        return Ok(sessions);
    }

    /// <summary>
    /// Получить запись по идентификатору.
    /// </summary>
    /// <param name="id">Идентификатор записи.</param>
    /// <returns>Данные найденной записи.</returns>
    [HttpGet("{id:int}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public ActionResult<TrainingSessionDto> GetById(int id)
    {
        var session = service.GetById(id);

        if (session is null)
        {
            return NotFound();
        }

        return Ok(session);
    }

    /// <summary>
    /// Создать запись на занятие.
    /// </summary>
    /// <param name="dto">Данные для создания записи на занятие.</param>
    /// <returns>Созданная запись на занятие.</returns>
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public ActionResult<TrainingSessionDto> Create(
        CreateTrainingSessionDto dto)
    {
        var session = service.Create(dto);

        return CreatedAtAction(
            nameof(GetById),
            new { id = session.Id },
            session);
    }

    /// <summary>
    /// Изменить запись на занятие.
    /// </summary>
    /// <param name="id">Идентификатор изменяемой записи.</param>
    /// <param name="dto">Новые данные записи на занятие.</param>
    /// <returns>Результат обновления записи.</returns>
    [HttpPut("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public IActionResult Update(int id, CreateTrainingSessionDto dto)
    {
        if (!service.Update(id, dto))
        {
            return NotFound();
        }

        return NoContent();
    }

    /// <summary>
    /// Удалить запись на занятие.
    /// </summary>
    /// <param name="id">Идентификатор удаляемой записи.</param>
    /// <returns>Результат удаления записи.</returns>
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public IActionResult Delete(int id)
    {
        service.Delete(id);

        return NoContent();
    }
}
