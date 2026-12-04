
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
[Route("api/trainers")]
public class TrainersController(TrainerService service, ILogger<TrainersController> logger) : ControllerBase
{
    /// <summary>
    /// Получить всех тренеров.
    /// </summary>
    /// <returns>Список всех тренеров.</returns>
    [HttpGet]
    public ActionResult<IReadOnlyList<TrainerDto>> GetAll()
    {
        return Ok(service.GetAll());
    }

    /// <summary>
    /// Получить тренеров со стажем не менее 5 лет.
    /// </summary>
    /// <returns>Список тренеров со стажем не менее 5 лет.</returns>
    [HttpGet("experienced")]
    public ActionResult<IReadOnlyList<TrainerDto>> GetExperienced()
    {
        return Ok(service.GetExperienced());
    }

    /// <summary>
    /// Получить пять самых популярных тренеров.
    /// </summary>
    /// <returns>Список пяти самых популярных тренеров.</returns>
    [HttpGet("top-5")]
    public ActionResult<IReadOnlyList<TrainerDto>> GetTopFive()
    {
        return Ok(service.GetTopFive());
    }

    /// <summary>
    /// Получить тренера по идентификатору.
    /// </summary>
    /// <param name="id">Идентификатор тренера.</param>
    /// <returns>Данные найденного тренера.</returns>
    [HttpGet("{id:int}")]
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
    public ActionResult<TrainerDto> Create(CreateTrainerDto dto)
    {
        try
        {
            var trainer = service.Create(dto);

            logger.LogInformation(
                "Создан тренер с ID {Id}", trainer.Id);

            return CreatedAtAction(
                nameof(GetById),
                new { id = trainer.Id },
                trainer);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(ex.Message);
        }
    }

    /// <summary>
    /// Обновить информацию о тренере.
    /// </summary>
    /// <param name="id">Идентификатор обновляемого тренера.</param>
    /// <param name="dto">Новые данные тренера.</param>
    /// <returns>Результат обновления тренера.</returns>
    [HttpPut("{id:int}")]
    public IActionResult Update(int id, CreateTrainerDto dto)
    {
        try
        {
            if (!service.Update(id, dto))
            {
                return NotFound();
            }

            logger.LogInformation(
                "Обновлён тренер с ID {Id}", id);

            return NoContent();
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(ex.Message);
        }
    }

    /// <summary>
    /// Удалить тренера.
    /// </summary>
    /// <param name="id">Идентификатор удаляемого тренера.</param>
    /// <returns>Результат удаления тренера.</returns>
    [HttpDelete("{id:int}")]
    public IActionResult Delete(int id)
    {
        try
        {
            if (service.Delete(id))
            {
                logger.LogInformation(
                    "Удалён тренер с ID {Id}", id);
            }

            return NoContent();
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(ex.Message);
        }
    }
}
