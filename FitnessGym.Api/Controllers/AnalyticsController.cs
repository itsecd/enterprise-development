using FitnessGym.Contracts.Dtos;
using FitnessGym.Contracts.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FitnessGym.Api.Controllers;

/// <summary>
/// Выполняет аналитические запросы по данным фитнес-клуба
/// </summary>
[Authorize]
[ApiController]
[Route("api/[controller]")]
public class AnalyticsController(IAnalyticsService service) : ControllerBase
{
    /// <summary>
    /// Тренеры со стажем не менее заданного
    /// </summary>
    /// <param name="minExperience">Минимальный стаж (по умолчанию 5 лет)</param>
    [HttpGet("experienced-trainers")]
    [ProducesResponseType(typeof(IReadOnlyList<TrainerDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<TrainerDto>>> GetExperiencedTrainers([FromQuery] int minExperience = 5)
    {
        var trainers = await service.GetExperiencedTrainersAsync(minExperience);
        return Ok(trainers);
    }

    /// <summary>
    /// Проверяет доступность зала в указанный момент
    /// </summary>
    /// <param name="hallName">Название зала</param>
    /// <param name="moment">Момент времени</param>
    [HttpGet("hall-availability")]
    [ProducesResponseType(typeof(bool), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<bool>> IsHallAvailable([FromQuery] string hallName, [FromQuery] DateTime moment)
    {
        var available = await service.IsHallAvailableAsync(hallName, moment);
        return Ok(available);
    }

    /// <summary>
    /// Клиенты с просроченным абонементом, упорядоченные по ФИО
    /// </summary>
    /// <param name="currentDate">Дата проверки (по умолчанию сегодня)</param>
    [HttpGet("expired-subscriptions")]
    [ProducesResponseType(typeof(IReadOnlyList<ClientDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<ClientDto>>> GetExpiredSubscriptions([FromQuery] DateOnly? currentDate = null)
    {
        var date = currentDate ?? DateOnly.FromDateTime(DateTime.UtcNow);
        var clients = await service.GetClientsWithExpiredSubscriptionAsync(date);
        return Ok(clients);
    }

    /// <summary>
    /// Занятия за указанный месяц в выбранном зале
    /// </summary>
    /// <param name="year">Год</param>
    /// <param name="month">Месяц</param>
    /// <param name="hallName">Название зала</param>
    [HttpGet("sessions-by-hall")]
    [ProducesResponseType(typeof(IReadOnlyList<TrainingSessionDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<TrainingSessionDto>>> GetSessionsForMonthInHall(
        [FromQuery] int year,
        [FromQuery] int month,
        [FromQuery] string hallName)
    {
        var sessions = await service.GetSessionsForMonthInHallAsync(year, month, hallName);
        return Ok(sessions);
    }

    /// <summary>
    /// Топ-5 наиболее популярных тренеров
    /// </summary>
    [HttpGet("top-5-trainers")]
    [ProducesResponseType(typeof(IReadOnlyList<TrainerPopularityDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<TrainerPopularityDto>>> GetTop5PopularTrainers()
    {
        var trainers = await service.GetTop5PopularTrainersAsync();
        return Ok(trainers);
    }
}
