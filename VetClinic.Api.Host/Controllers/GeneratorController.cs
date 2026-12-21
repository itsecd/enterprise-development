using Microsoft.AspNetCore.Mvc;
using NATS.Client.Core;

namespace VetClinic.Api.Host.Controllers;
/// <summary>
/// Контроллер, который отвечает за запросы к генератору данных
/// </summary>
/// <param name="nats">Связь с брокером</param>
/// <param name="configuration">Конфигурация</param>
/// <param name="logger">Логгер</param>
[ApiController]
[Route("api/[controller]")]
[ProducesResponseType(StatusCodes.Status202Accepted)]
[ProducesResponseType(StatusCodes.Status499ClientClosedRequest)]
[ProducesResponseType(StatusCodes.Status499ClientClosedRequest)]
[ProducesResponseType(StatusCodes.Status500InternalServerError)]
[ProducesResponseType(StatusCodes.Status503ServiceUnavailable)]
public class GeneratorController(
    INatsConnection nats,
    IConfiguration configuration,
    ILogger<GeneratorController> logger) : ControllerBase
{
    private readonly string _requestSubject = configuration.GetSection("Nats")["RequestSubject"]
        ?? "vetclinic.appointments.generate";

    private readonly int _maxCount = configuration.GetValue<int>("Generator:MaxCount", 100);

    /// <summary>
    /// Отправляет команду через NATS на генерацию приёмных листов
    /// </summary>
    /// <param name="count">Количество приёмных листов для генерации</param>
    /// <param name="ct">Токен отмены операции</param>
    [HttpPost("appointments")]
    [EndpointSummary("Отправляет команду через NATS на генерацию приёмных листов")]
    public async Task<IActionResult> RequestGeneration([FromQuery] int count = 5, CancellationToken ct = default)
    {
        if (count < 1 || count > _maxCount)
        {
            return BadRequest($"Количество должно быть от 1 до {_maxCount}.");
        }

        try
        {
            logger.LogInformation("Отправка команды в NATS ({Subject}) на генерацию {Count} записей", _requestSubject, count);
            await nats.PublishAsync(_requestSubject, count, cancellationToken: ct);

            return Accepted(new { Message = $"Команда на генерацию {count} записей отправлена в NATS." });
        }
        catch (NatsException exception)
        {
            logger.LogError(exception, "Ошибка брокера NATS при отправке команды генерации в тему {Subject}", _requestSubject);
            return StatusCode(StatusCodes.Status503ServiceUnavailable, "Брокер сообщений NATS временно недоступен.");
        }
        catch (OperationCanceledException) when (ct.IsCancellationRequested)
        {
            logger.LogWarning("Запрос на генерацию {Count} записей был отменён клиентом", count);
            return StatusCode(StatusCodes.Status499ClientClosedRequest);
        }
        catch (Exception exception)
        {
            logger.LogError(exception, "Непредвиденная ошибка при отправке команды генерации {Count} записей", count);
            return StatusCode(StatusCodes.Status500InternalServerError);
        }
    }
}