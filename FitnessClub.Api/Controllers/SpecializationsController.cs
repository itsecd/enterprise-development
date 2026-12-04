
using FitnessClub.Contracts.Dtos.Specializations;
using FitnessClub.Application.Services;
using Microsoft.AspNetCore.Mvc;

namespace FitnessClub.Api.Controllers;

/// <summary>
/// Контроллер для управления специализациями тренеров.
/// </summary>
/// <param name="service">Сервис для работы со специализациями.</param>
/// <param name="logger">Сервис для записи событий в журнал.</param>
[ApiController]
[Route("api/specializations")]
public class SpecializationsController(SpecializationService service, ILogger<SpecializationsController> logger) : ControllerBase
{
    /// <summary>
    /// Получить все специализации.
    /// </summary>
    /// <returns>Список всех специализаций.</returns>
    [HttpGet]
    public ActionResult<IReadOnlyList<SpecializationDto>> GetAll()
    {
        return Ok(service.GetAll());
    }

    /// <summary>
    /// Получить специализацию по идентификатору.
    /// </summary>
    /// <param name="id">Идентификатор специализации.</param>
    /// <returns>Данные найденной специализации.</returns>
    [HttpGet("{id:int}")]
    public ActionResult<SpecializationDto> GetById(int id)
    {
        var specialization = service.GetById(id);

        if (specialization is null)
        {
            return NotFound();
        }

        return Ok(specialization);
    }

    /// <summary>
    /// Создать специализацию.
    /// </summary>
    /// <param name="dto">Данные для создания специализации.</param>
    /// <returns>Созданная специализация.</returns>
    [HttpPost]
    public ActionResult<SpecializationDto> Create(CreateSpecializationDto dto)
    {
        try
        {
            var specialization = service.Create(dto);

            logger.LogInformation(
                "Создана специализация с ID {Id}",
                specialization.Id);

            return CreatedAtAction(
                nameof(GetById),
                new { id = specialization.Id },
                specialization);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    /// <summary>
    /// Обновить специализацию.
    /// </summary>
    /// <param name="id">Идентификатор обновляемой специализации.</param>
    /// <param name="dto">Новые данные специализации.</param>
    /// <returns>Результат обновления специализации.</returns>
    [HttpPut("{id:int}")]
    public IActionResult Update(int id, CreateSpecializationDto dto)
    {
        try
        {
            if (!service.Update(id, dto))
            {
                return NotFound();
            }

            logger.LogInformation(
                "Обновлена специализация с ID {Id}", id);

            return NoContent();
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    /// <summary>
    /// Удалить специализацию.
    /// </summary>
    /// <param name="id">Идентификатор удаляемой специализации</param>
    /// <returns>Результат удаления специализации.</returns>
    [HttpDelete("{id:int}")]
    public IActionResult Delete(int id)
    {
        try
        {
            if (service.Delete(id))
            {
                logger.LogInformation(
                    "Удалена специализация с ID {Id}", id);
            }

            return NoContent();
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(ex.Message);
        }
    }
}
