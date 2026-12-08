using FitnessGym.Contracts.Dtos;
using FitnessGym.Contracts.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FitnessGym.Api.Controllers;

/// <summary>
/// Работает с записями клиентов на занятия
/// </summary>
[Authorize]
[ApiController]
[Route("api/[controller]")]
public class TrainingSessionsController(
    ITrainingSessionService service,
    ILogger<TrainingSessionsController> logger) : ControllerBase
{
    /// <summary>
    /// Возвращает все занятия
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<TrainingSessionDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<TrainingSessionDto>>> GetAll()
    {
        var sessions = await service.GetAllAsync();
        return Ok(sessions);
    }

    /// <summary>
    /// Возвращает занятие по идентификатору
    /// </summary>
    /// <param name="id">Идентификатор занятия</param>
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(TrainingSessionDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<TrainingSessionDto>> GetById(int id)
    {
        var session = await service.GetByIdAsync(id);
        if (session is null)
        {
            logger.LogWarning("Занятие {SessionId} не найдено", id);
            return NotFound();
        }

        return Ok(session);
    }

    /// <summary>
    /// Создаёт новую запись на занятие
    /// </summary>
    /// <param name="request">Данные для создания</param>
    [HttpPost]
    [ProducesResponseType(typeof(TrainingSessionDto), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<TrainingSessionDto>> Create([FromBody] TrainingSessionEditDto request)
    {
        var session = await service.CreateAsync(request);
        return CreatedAtAction(nameof(GetById), new { id = session.Id }, session);
    }

    /// <summary>
    /// Удаляет запись о занятии
    /// </summary>
    /// <param name="id">Идентификатор занятия</param>
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(int id)
    {
        var deleted = await service.DeleteAsync(id);
        if (!deleted)
        {
            logger.LogWarning("Занятие {SessionId} для удаления не найдено", id);
            return NotFound();
        }

        return NoContent();
    }
}
