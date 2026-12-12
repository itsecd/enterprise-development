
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
    /// <returns>Список всех тренеров.</returns>
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public ActionResult<IReadOnlyList<TrainerDto>> GetAll()
    {
        return Ok(service.GetAll());
    }

    /// <summary>
    /// Получить тренеров со стажем не менее 5 лет.
    /// </summary>
    /// <returns>Список тренеров со стажем не менее 5 лет.</returns>
    [HttpGet("experienced")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public ActionResult<IReadOnlyList<TrainerDto>> GetExperienced()
    {
        return Ok(service.GetExperienced());
    }

    /// <summary>
    /// Получить пять самых популярных тренеров.
    /// </summary>
    /// <returns>До пяти самых популярных тренеров с количеством записей на занятия.</returns>
    [HttpGet("top-5")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public ActionResult<IReadOnlyList<PopularTrainerDto>> GetTopFive()
    {
        return Ok(service.GetTopFive());
    }

    /// <summary>
    /// Получить тренера по идентификатору.
    /// </summary>
    /// <param name="id">Идентификатор тренера.</param>
    /// <returns>Данные найденного тренера.</returns>
    [HttpGet("{id:int}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public ActionResult<TrainerDto> GetById(int id)
    {
        var trainer = service.GetById(id);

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
    /// <returns>Созданный тренер.</returns>
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public ActionResult<TrainerDto> Create(CreateTrainerDto dto)
    {
        var trainer = service.Create(dto);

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
    /// <returns>Результат обновления тренера.</returns>
    [HttpPut("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public IActionResult Update(int id, CreateTrainerDto dto)
    {
        if (!service.Update(id, dto))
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
    /// <returns>Результат удаления тренера.</returns>
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public IActionResult Delete(int id)
    {
        if (service.Delete(id))
        {
            logger.LogInformation(
                "Удалён тренер с ID {Id}", id);
        }

        return NoContent();
    }
}
