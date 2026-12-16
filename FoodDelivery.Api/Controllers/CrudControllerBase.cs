using FoodDelivery.Application.Contracts.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace FoodDelivery.Api.Controllers;

/// <summary>
/// Базовый контроллер для CRUD-операций над сущностями
/// </summary>
[Route("api/[controller]")]
[ApiController]
public abstract class CrudControllerBase<TDto, TCreateUpdateDto, TKey>(
    IApplicationService<TDto, TCreateUpdateDto, TKey> appService,
    ILogger<CrudControllerBase<TDto, TCreateUpdateDto, TKey>> logger) : ControllerBase
    where TDto : class
    where TCreateUpdateDto : class
    where TKey : struct
{
    /// <summary>
    /// Добавление новой записи
    /// </summary>
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<TDto>> Create(TCreateUpdateDto newDto)
    {
        logger.LogInformation("{Method} method of {Controller} is called with {@Dto} parameter", nameof(Create), GetType().Name, newDto);
        try
        {
            var res = await appService.Create(newDto);
            logger.LogInformation("{Method} method of {Controller} executed successfully", nameof(Create), GetType().Name);
            return CreatedAtAction(nameof(Create), res);
        }
        catch (KeyNotFoundException ex)
        {
            logger.LogWarning(ex, "Not found during {Method} method of {Controller}", nameof(Create), GetType().Name);
            return NotFound(ex.Message);
        }
        catch (ArgumentException ex)
        {
            logger.LogWarning(ex, "Validation error during {Method} method of {Controller}", nameof(Create), GetType().Name);
            return BadRequest(ex.Message);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "An exception happened during {Method} method of {Controller}", nameof(Create), GetType().Name);
            return StatusCode(StatusCodes.Status500InternalServerError, "Произошла внутренняя ошибка сервера");
        }
    }

    /// <summary>
    /// Изменение имеющихся данных
    /// </summary>
    [HttpPut("{id}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<TDto>> Edit(TKey id, TCreateUpdateDto newDto)
    {
        logger.LogInformation("{Method} method of {Controller} is called with {Key}, {@Dto} parameters", nameof(Edit), GetType().Name, id, newDto);
        try
        {
            var res = await appService.Update(newDto, id);
            logger.LogInformation("{Method} method of {Controller} executed successfully", nameof(Edit), GetType().Name);
            return Ok(res);
        }
        catch (KeyNotFoundException ex)
        {
            logger.LogWarning(ex, "Entity {Id} not found in {Method} method of {Controller}", id, nameof(Edit), GetType().Name);
            return NotFound(ex.Message);
        }
        catch (ArgumentException ex)
        {
            logger.LogWarning(ex, "Validation error in {Method} method of {Controller}", nameof(Edit), GetType().Name);
            return BadRequest(ex.Message);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "An exception happened during {Method} method of {Controller}", nameof(Edit), GetType().Name);
            return StatusCode(StatusCodes.Status500InternalServerError, "Произошла внутренняя ошибка сервера");
        }
    }

    /// <summary>
    /// Удаление записи по идентификатору
    /// </summary>
    [HttpDelete("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> Delete(TKey id)
    {
        logger.LogInformation("{Method} method of {Controller} is called with {Id} parameter", nameof(Delete), GetType().Name, id);
        try
        {
            var res = await appService.Delete(id);
            logger.LogInformation("{Method} method of {Controller} executed successfully", nameof(Delete), GetType().Name);
            return res ? NoContent() : NotFound($"Запись с идентификатором {id} не найдена");
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "An exception happened during {Method} method of {Controller}", nameof(Delete), GetType().Name);
            return StatusCode(StatusCodes.Status500InternalServerError, "Произошла внутренняя ошибка сервера");
        }
    }

    /// <summary>
    /// Получение списка всех записей
    /// </summary>
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<IList<TDto>>> GetAll()
    {
        logger.LogInformation("{Method} method of {Controller} is called", nameof(GetAll), GetType().Name);
        try
        {
            var res = await appService.GetAll();
            logger.LogInformation("{Method} method of {Controller} executed successfully", nameof(GetAll), GetType().Name);
            return Ok(res);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "An exception happened during {Method} method of {Controller}", nameof(GetAll), GetType().Name);
            return StatusCode(StatusCodes.Status500InternalServerError, "Произошла внутренняя ошибка сервера");
        }
    }

    /// <summary>
    /// Получение записи по идентификатору
    /// </summary>
    [HttpGet("{id}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<TDto>> Get(TKey id)
    {
        logger.LogInformation("{Method} method of {Controller} is called with {Id} parameter", nameof(Get), GetType().Name, id);
        try
        {
            var res = await appService.Get(id);
            logger.LogInformation("{Method} method of {Controller} executed successfully", nameof(Get), GetType().Name);
            return res is not null ? Ok(res) : NotFound($"Запись с идентификатором {id} не найдена");
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "An exception happened during {Method} method of {Controller}", nameof(Get), GetType().Name);
            return StatusCode(StatusCodes.Status500InternalServerError, "Произошла внутренняя ошибка сервера");
        }
    }
}
