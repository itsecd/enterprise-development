using Microsoft.AspNetCore.Mvc;
using Museum.Application.Repositories;
using Museum.Contracts;

namespace Museum.Api.Controllers;

/// <summary>
/// REST API для посетителей.
/// </summary>
/// <param name="repository">Репозиторий данных.</param>
/// <param name="logger">Средство ведения журнала.</param>
[ApiController]
[Route("api/visitors")]
public class VisitorsController(IVisitorsRepository repository, ILogger<VisitorsController> logger) : ControllerBase
{
    /// <summary>
    /// Возвращает посетителей.
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<VisitorResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<IReadOnlyList<VisitorResponse>>> GetAll()
    {
        try
        {
            return Ok(await repository.GetAllAsync());
        }
        catch (Exception exception)
        {
            logger.LogError(exception, "Ошибка: получение списка посетителей");
            return StatusCode(StatusCodes.Status500InternalServerError, "Internal server error.");
        }
    }

    /// <summary>
    /// Возвращает посетителя по идентификатору.
    /// </summary>
    /// <param name="id">Идентификатор записи.</param>
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(VisitorResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<VisitorResponse>> GetById(int id)
    {
        try
        {
            var result = await repository.GetByIdAsync(id);
            if (result is null) return NotFound();
            return Ok(result);
        }
        catch (Exception exception)
        {
            logger.LogError(exception, "Ошибка: получение записи Visitor");
            return StatusCode(StatusCodes.Status500InternalServerError, "Internal server error.");
        }
    }

    /// <summary>
    /// Создаёт посетителя.
    /// </summary>
    /// <param name="request">Данные запроса.</param>
    [HttpPost]
    [ProducesResponseType(typeof(VisitorResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<VisitorResponse>> Create(VisitorRequest request)
    {
        try
        {
            if (!IsValid(request))
                return BadRequest("Invalid visitor data.");
            var result = await repository.CreateAsync(request);
            logger.LogInformation("Создана запись Visitor с Id={Id}", result.Id);
            return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
        }
        catch (Exception exception)
        {
            logger.LogError(exception, "Ошибка: создание записи Visitor");
            return StatusCode(StatusCodes.Status500InternalServerError, "Internal server error.");
        }
    }

    /// <summary>
    /// Изменяет посетителя.
    /// </summary>
    /// <param name="id">Идентификатор записи.</param>
    /// <param name="request">Данные запроса.</param>
    [HttpPut("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> Update(int id, VisitorRequest request)
    {
        try
        {
            if (!IsValid(request))
                return BadRequest("Invalid visitor data.");
            if (!await repository.UpdateAsync(id, request)) return NotFound();
            logger.LogInformation("Изменена запись Visitor с Id={Id}", id);
            return NoContent();
        }
        catch (Exception exception)
        {
            logger.LogError(exception, "Ошибка: изменение записи Visitor");
            return StatusCode(StatusCodes.Status500InternalServerError, "Internal server error.");
        }
    }

    /// <summary>
    /// Удаляет посетителя.
    /// </summary>
    /// <param name="id">Идентификатор записи.</param>
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> Delete(int id)
    {
        try
        {
            if (!await repository.DeleteAsync(id)) return NotFound();
            logger.LogInformation("Удалена запись Visitor: Id={Id}", id);
            return NoContent();
        }
        catch (Exception exception)
        {
            logger.LogError(exception, "Ошибка: удаление записи Visitor");
            return StatusCode(StatusCodes.Status500InternalServerError, "Internal server error.");
        }
    }

    /// <summary>
    /// Проверяет данные запроса.
    /// </summary>
    /// <param name="request">Данные запроса.</param>
    private static bool IsValid(VisitorRequest request)
    {
        return !string.IsNullOrWhiteSpace(request.FullName)
            && !string.IsNullOrWhiteSpace(request.Phone)
            && request.BirthDate != default
            && request.BirthDate <= DateOnly.FromDateTime(DateTime.Today);
    }
}
