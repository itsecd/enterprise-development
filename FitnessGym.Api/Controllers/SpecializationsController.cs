using FitnessGym.Contracts.Dtos;
using FitnessGym.Contracts.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FitnessGym.Api.Controllers;

/// <summary>
/// Работает со справочником специализаций
/// </summary>
[Authorize]
[ApiController]
[Route("api/[controller]")]
public class SpecializationsController(
    ISpecializationService service,
    ILogger<SpecializationsController> logger) : ControllerBase
{
    /// <summary>
    /// Возвращает все специализации
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<SpecializationDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<SpecializationDto>>> GetAll()
    {
        var specializations = await service.GetAllAsync();
        return Ok(specializations);
    }

    /// <summary>
    /// Возвращает специализацию по идентификатору
    /// </summary>
    /// <param name="id">Идентификатор специализации</param>
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(SpecializationDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<SpecializationDto>> GetById(int id)
    {
        var specialization = await service.GetByIdAsync(id);
        if (specialization is null)
        {
            logger.LogWarning("Специализация {SpecializationId} не найдена", id);
            return NotFound();
        }

        return Ok(specialization);
    }

    /// <summary>
    /// Создаёт новую специализацию
    /// </summary>
    /// <param name="request">Название специализации</param>
    [HttpPost]
    [ProducesResponseType(typeof(SpecializationDto), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<ActionResult<SpecializationDto>> Create([FromBody] SpecializationEditDto request)
    {
        var specialization = await service.CreateAsync(request);
        return CreatedAtAction(nameof(GetById), new { id = specialization.Id }, specialization);
    }

    /// <summary>
    /// Удаляет специализацию
    /// </summary>
    /// <param name="id">Идентификатор специализации</param>
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Delete(int id)
    {
        var deleted = await service.DeleteAsync(id);
        if (!deleted)
        {
            logger.LogWarning("Специализация {SpecializationId} для удаления не найдена", id);
            return NotFound();
        }

        return NoContent();
    }
}
