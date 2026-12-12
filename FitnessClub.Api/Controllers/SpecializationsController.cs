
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
[ProducesResponseType(StatusCodes.Status500InternalServerError)]
[Route("api/specializations")]
public class SpecializationsController(ISpecializationService service, ILogger<SpecializationsController> logger) : ControllerBase
{
    /// <summary>
    /// Получить все специализации.
    /// </summary>
    /// <returns>Список всех специализаций.</returns>
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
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
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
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
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public ActionResult<SpecializationDto> Create(CreateSpecializationDto dto)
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

    /// <summary>
    /// Обновить специализацию.
    /// </summary>
    /// <param name="id">Идентификатор обновляемой специализации.</param>
    /// <param name="dto">Новые данные специализации.</param>
    /// <returns>Результат обновления специализации.</returns>
    [HttpPut("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public IActionResult Update(int id, CreateSpecializationDto dto)
    {
        if (!service.Update(id, dto))
        {
            return NotFound();
        }

        logger.LogInformation(
            "Обновлена специализация с ID {Id}", id);

        return NoContent();
    }

    /// <summary>
    /// Удалить специализацию.
    /// </summary>
    /// <param name="id">Идентификатор удаляемой специализации</param>
    /// <returns>Результат удаления специализации.</returns>
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public IActionResult Delete(int id)
    {
        if (service.Delete(id))
        {
            logger.LogInformation(
                "Удалена специализация с ID {Id}", id);
        }

        return NoContent();
    }
}
