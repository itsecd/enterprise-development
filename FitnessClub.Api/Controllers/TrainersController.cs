
using FitnessClub.Contracts.Dtos.Trainers;
using FitnessClub.Application.Services;
using Microsoft.AspNetCore.Mvc;

namespace FitnessClub.Api.Controllers;

/// <summary>
/// Контроллер для управления тренерами фитнес-клуба.
/// </summary>
/// <param name="service">Сервис для работы с тренерами.</param>
/// <param name="logger">Сервис для записи событий в журнал.</param>
[ApiController]
[ProducesResponseType(StatusCodes.Status500InternalServerError)]
[Route("api/trainers")]
public class TrainersController(ITrainerService service, ILogger<TrainersController> logger) : ControllerBase
{
    /// <summary>
    /// Получить всех тренеров.
    /// </summary>
    /// <param name="cancellationToken">Токен отмены запроса.</param>
    /// <returns>Список всех тренеров.</returns>
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<TrainerDto>>> GetAll(CancellationToken cancellationToken)
    {
        return Ok(await service.GetAllAsync(cancellationToken));
    }

    /// <summary>
    /// Получить тренеров со стажем не менее 5 лет.
    /// </summary>
    /// <param name="cancellationToken">Токен отмены запроса.</param>
    /// <returns>Список тренеров со стажем не менее 5 лет.</returns>
    [HttpGet("experienced")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<TrainerDto>>> GetExperienced(CancellationToken cancellationToken)
    {
        return Ok(await service.GetExperiencedAsync(cancellationToken));
    }

    /// <summary>
    /// Получить пять самых популярных тренеров.
    /// </summary>
    /// <param name="cancellationToken">Токен отмены запроса.</param>
    /// <returns>До пяти самых популярных тренеров с количеством записей на занятия.</returns>
    [HttpGet("top-5")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<PopularTrainerDto>>> GetTopFive(
        CancellationToken cancellationToken)
    {
        return Ok(await service.GetTopFiveAsync(cancellationToken));
    }

    /// <summary>
    /// Получить тренера по идентификатору.
    /// </summary>
    /// <param name="id">Идентификатор тренера.</param>
    /// <param name="cancellationToken">Токен отмены запроса.</param>
    /// <returns>Данные найденного тренера.</returns>
    [HttpGet("{id:int}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<TrainerDto>> GetById(int id, CancellationToken cancellationToken)
    {
        var trainer = await service.GetByIdAsync(id, cancellationToken);

        if (trainer is null)
        {
            return NotFound();
        }

        return Ok(trainer);
    }

    /// <summary>
    /// Создать нового тренера.
    /// </summary>
    /// <param name="dto">Данные для создания тренера.</param>
    /// <param name="cancellationToken">Токен отмены запроса.</param>
    /// <returns>Созданный тренер.</returns>
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<TrainerDto>> Create(CreateTrainerDto dto, CancellationToken cancellationToken)
    {
        var trainer = await service.CreateAsync(dto, cancellationToken);

        logger.LogInformation(
            "Создан тренер с ID {Id}", trainer.Id);

        return CreatedAtAction(
            nameof(GetById),
            new { id = trainer.Id },
            trainer);
    }

    /// <summary>
    /// Обновить информацию о тренере.
    /// </summary>
    /// <param name="id">Идентификатор обновляемого тренера.</param>
    /// <param name="dto">Новые данные тренера.</param>
    /// <param name="cancellationToken">Токен отмены запроса.</param>
    /// <returns>Результат обновления тренера.</returns>
    [HttpPut("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Update(int id, CreateTrainerDto dto, CancellationToken cancellationToken)
    {
        if (!await service.UpdateAsync(id, dto, cancellationToken))
        {
            return NotFound();
        }

        logger.LogInformation(
            "Обновлён тренер с ID {Id}", id);

        return NoContent();
    }

    /// <summary>
    /// Удалить тренера.
    /// </summary>
    /// <param name="id">Идентификатор удаляемого тренера.</param>
    /// <param name="cancellationToken">Токен отмены запроса.</param>
    /// <returns>Результат удаления тренера.</returns>
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        if (await service.DeleteAsync(id, cancellationToken))
        {
            logger.LogInformation(
                "Удалён тренер с ID {Id}", id);
        }

        return NoContent();
    }
}
