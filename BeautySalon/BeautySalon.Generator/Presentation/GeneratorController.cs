using BeautySalon.Application.Contracts.Appointments;
using BeautySalon.Generator.Domain;
using BeautySalon.Generator.Infrastructure;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;

namespace BeautySalon.Generator.Presentation;

/// <summary>
/// Контроллер для ручной генерации
/// </summary>
/// <param name="producerService">Служба отправки сообщений</param>
/// <param name="logger">Логгер</param>
[Route("api/[controller]")]
[ApiController]
public class GeneratorController(IProducerService producerService, ILogger<GeneratorController> logger) : ControllerBase
{
    /// <summary>
    /// Генерирует записи и отправляет их в брокер пачками
    /// </summary>
    /// <param name="batchSize">Размер пачки</param>
    /// <param name="payloadLimit">Общее количество записей</param>
    /// <param name="waitTime">Пауза между пачками в секундах</param>
    /// <param name="cancellationToken">Токен отмены</param>
    /// <returns>Список отправленных контрактов</returns>
    [HttpGet]
    [ProducesResponseType(200)]
    [ProducesResponseType(400)]
    [ProducesResponseType(500)]
    public async Task<ActionResult<List<AppointmentCreateUpdateDto>>> Get(
        [FromQuery] int batchSize,
        [FromQuery] int payloadLimit,
        [FromQuery] int waitTime,
        CancellationToken cancellationToken)
    {
        if (batchSize <= 0 || payloadLimit <= 0 || waitTime < 0)
        {
            return BadRequest("batchSize и payloadLimit должны быть больше 0, waitTime не может быть отрицательным");
        }

        logger.LogInformation("Ручная генерация {limit} записей пачками по {batch} с паузой {time} с",
            payloadLimit, batchSize, waitTime);
        try
        {
            var sent = new List<AppointmentCreateUpdateDto>(payloadLimit);
            while (sent.Count < payloadLimit)
            {
                var batch = AppointmentGenerator.Generate(Math.Min(batchSize, payloadLimit - sent.Count));
                await producerService.SendAsync(batch, cancellationToken);
                sent.AddRange(batch);
                await Task.Delay(TimeSpan.FromSeconds(waitTime), cancellationToken);
            }

            logger.LogInformation("{method} в {controller} выполнен успешно", nameof(Get), GetType().Name);
            return Ok(sent);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Ошибка в методе {method} контроллера {controller}", nameof(Get), GetType().Name);
            return StatusCode(StatusCodes.Status500InternalServerError, "Внутренняя ошибка сервера");
        }
    }
}
