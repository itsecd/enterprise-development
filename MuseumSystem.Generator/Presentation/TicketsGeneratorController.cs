using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using MuseumSystem.Contracts.Models;
using MuseumSystem.Generator.Domain;
using MuseumSystem.Generator.Infrastructure;
using MuseumSystem.Generator.Options;

namespace MuseumSystem.Generator.Presentation;

/// <summary>
/// Контроллер ручного запуска генерации контрактов билетов
/// </summary>
/// <param name="producer">Служба отправки контрактов</param>
/// <param name="options">Настройки генератора</param>
/// <param name="logger">Логгер</param>
[ApiController]
[Route("api/generator")]
public class TicketsGeneratorController(
    IProducerService producer,
    IOptions<GeneratorOptions> options,
    ILogger<TicketsGeneratorController> logger) : ControllerBase
{
    private readonly GeneratorOptions _settings = options.Value;

    /// <summary>
    /// Генерирует и отправляет заданное число контрактов билетов
    /// </summary>
    /// <param name="batchSize">Размер одной пачки</param>
    /// <param name="payloadLimit">Общее количество контрактов</param>
    /// <param name="waitTime">Пауза между пачками в секундах</param>
    /// <param name="cancellationToken">Токен отмены</param>
    /// <returns>Список отправленных контрактов</returns>
    [HttpGet]
    [ProducesResponseType(typeof(IList<TicketCreateRequest>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<IList<TicketCreateRequest>>> Generate(
        [FromQuery] int batchSize = 5,
        [FromQuery] int payloadLimit = 20,
        [FromQuery] int waitTime = 2,
        CancellationToken cancellationToken = default)
    {
        if (batchSize <= 0 || payloadLimit <= 0 || waitTime < 0)
            return BadRequest("batchSize и payloadLimit должны быть больше нуля, waitTime не может быть отрицательным");

        logger.LogInformation(
            "Ручная генерация: batchSize={BatchSize}, payloadLimit={PayloadLimit}, waitTime={WaitTime} с",
            batchSize, payloadLimit, waitTime);

        var all = new List<TicketCreateRequest>(payloadLimit);
        var sent = 0;

        while (sent < payloadLimit && !cancellationToken.IsCancellationRequested)
        {
            var batch = TicketGenerator.GenerateBatch(
                Math.Min(batchSize, payloadLimit - sent),
                _settings.MaxExcursionId,
                _settings.MaxVisitorId);

            await producer.SendAsync(batch, cancellationToken);
            sent += batch.Count;
            all.AddRange(batch);

            if (sent < payloadLimit)
                await Task.Delay(TimeSpan.FromSeconds(waitTime), cancellationToken);
        }

        logger.LogInformation("Ручная генерация завершена: отправлено {Sent} билетов", sent);

        return Ok(all);
    }
}