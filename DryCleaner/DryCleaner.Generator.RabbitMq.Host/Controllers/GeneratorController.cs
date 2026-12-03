using DryCleaner.Application.Contracts.Order;
using DryCleaner.Generator.Generator;
using DryCleaner.Generator.Options;
using DryCleaner.Generator.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using System.ComponentModel.DataAnnotations;

namespace DryCleaner.Generator.RabbitMq.Host.Controllers;

/// <summary>
/// Контроллер для ручной генерации и отправки заказов.
/// </summary>
/// <param name="producerService">Сервис отправки заказов.</param>
/// <param name="options">Настройки генерации заказов.</param>
/// <param name="logger">Логгер для записи событий контроллера.</param>
[Route("api/[controller]")]
[ApiController]
public class GeneratorController(
    IProducerService producerService,
    IOptions<GeneratorOptions> options,
    ILogger<GeneratorController> logger) : ControllerBase
{
    /// <summary>
    /// Генерирует и отправляет заданное количество заказов пакетами.
    /// </summary>
    /// <param name="batchSize">Количество заказов в одном пакете.</param>
    /// <param name="payloadLimit">Общее количество отправляемых заказов.</param>
    /// <param name="waitTime">Пауза между отправками пакетов в секундах.</param>
    /// <param name="cancellationToken">Токен отмены запроса.</param>
    /// <returns>Код состояния 200 и отправленные заказы; 400 при неверных параметрах; 500 при ошибке отправки.</returns>
    [HttpGet]
    [ProducesResponseType(200)]
    [ProducesResponseType(400)]
    [ProducesResponseType(500)]
    public async Task<ActionResult<IList<OrderCreateUpdateDto>>> Get(
        [FromQuery, Range(1, int.MaxValue)] int batchSize,
        [FromQuery, Range(1, int.MaxValue)] int payloadLimit,
        [FromQuery, Range(0, int.MaxValue)] int waitTime,
        CancellationToken cancellationToken)
    {
        logger.LogInformation("{method} method of {Pcontroller} is called with parameters: batchSize={batchSize}, payloadLimit={payloadLimit}, waitTime={waitTime}.",
            nameof(Get), GetType().Name, batchSize, payloadLimit, waitTime);

        try
        {
            var settings = options.Value;
            var result = new List<OrderCreateUpdateDto>();

            while (result.Count < payloadLimit)
            {
                cancellationToken.ThrowIfCancellationRequested();

                var count = Math.Min(batchSize, payloadLimit - result.Count);
                var batch = OrderGenerator.Generate(count, settings.ClientIds, settings.ProductIds);

                await producerService.SendAsync(batch, cancellationToken);
                result.AddRange(batch);

                if (result.Count < payloadLimit)
                    await Task.Delay(TimeSpan.FromSeconds(waitTime), cancellationToken);
            }

            logger.LogInformation("{method} method of {Pcontroller} was called. Sent {count} orders.",
                nameof(Get), GetType().Name, result.Count);

            return Ok(result);
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            throw;
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "{method} method of {Pcontroller} ended with an error.",
                nameof(Get), GetType().Name);
            return StatusCode(500, ex.Message);
        }
    }
}