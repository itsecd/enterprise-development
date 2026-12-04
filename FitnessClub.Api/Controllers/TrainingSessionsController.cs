
using FitnessClub.Contracts.Dtos.TrainingSessions;
using FitnessClub.Application.Services;
using Microsoft.AspNetCore.Mvc;

namespace FitnessClub.Api.Controllers;

/// <summary>
/// Контроллер для работы с записями на занятия.
/// </summary>
/// <param name="service">Сервис для работы с записями на занятия.</param>
[ApiController]
[Route("api/training-sessions")]
public class TrainingSessionsController(TrainingSessionService service) : ControllerBase
{
    /// <summary>
    /// Получить все записи на занятия.
    /// </summary>
    /// <returns>Список всех записей на занятия.</returns>
    [HttpGet]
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
    public ActionResult<TrainingSessionDto> Create(
        CreateTrainingSessionDto dto)
    {
        try
        {
            var session = service.Create(dto);

            return CreatedAtAction(
                nameof(GetById),
                new { id = session.Id },
                session);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    /// <summary>
    /// Изменить запись на занятие.
    /// </summary>
    /// <param name="id">Идентификатор изменяемой записи.</param>
    /// <param name="dto">Новые данные записи на занятие.</param>
    /// <returns>Результат обновления записи.</returns>
    [HttpPut("{id:int}")]
    public IActionResult Update(int id, CreateTrainingSessionDto dto)
    {
        try
        {
            if (!service.Update(id, dto))
            {
                return NotFound();
            }

            return NoContent();
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    /// <summary>
    /// Удалить запись на занятие.
    /// </summary>
    /// <param name="id">Идентификатор удаляемой записи.</param>
    /// <returns>Результат удаления записи.</returns>
    [HttpDelete("{id:int}")]
    public IActionResult Delete(int id)
    {
        service.Delete(id);

        return NoContent();
    }
}
