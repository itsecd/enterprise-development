using DryCleaner.Application.Contracts.Order;
using DryCleaner.Generator.Generator;
using DryCleaner.Generator.Options;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace DryCleaner.Generator.Services;

/// <summary>
/// Служба для генерации и отправки заказов через заданные интервалы.
/// </summary>
/// <param name="options">Настройки генерации заказов.</param>
/// <param name="scopeFactory">Фабрика областей зависимостей.</param>
/// <param name="logger">Логгер для записи событий службы.</param>
public class GeneratorService(
    IOptions<GeneratorOptions> options,
    IServiceScopeFactory scopeFactory,
    ILogger<GeneratorService> logger) : BackgroundService
{
    /// <summary>
    /// Генерирует и отправляет заданное количество заказов пакетами.
    /// </summary>
    /// <param name="stoppingToken">Токен остановки приложения.</param>
    /// <returns>Задача генерации и отправки заказов.</returns>
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var settings = options.Value;

        logger.LogInformation("Starting to send {total} orders with {time}s interval with {batch} orders in batch.",
            settings.PayloadLimit, settings.WaitTime, settings.BatchSize);

        using var scope = scopeFactory.CreateScope();
        var producer = scope.ServiceProvider.GetRequiredService<IProducerService>();
        var sent = 0;

        while (sent < settings.PayloadLimit && !stoppingToken.IsCancellationRequested)
        {
            var count = Math.Min(settings.BatchSize, settings.PayloadLimit - sent);
            var batch = OrderGenerator.Generate(count, settings.ClientIds, settings.ProductIds);

            await SendWithRetry(producer, batch, settings, stoppingToken);
            sent += batch.Count;

            logger.LogInformation("Sent {sent} of {total} orders.", sent, settings.PayloadLimit);

            if (sent < settings.PayloadLimit)
                await Task.Delay(TimeSpan.FromSeconds(settings.WaitTime), stoppingToken);
        }

        if (sent == settings.PayloadLimit)
            logger.LogInformation("Finished sending {total} orders.", sent);
    }

    /// <summary>
    /// Повторяет отправку одного пакета при ошибке в пределах заданного количества попыток.
    /// </summary>
    /// <param name="producer">Сервис отправки заказов.</param>
    /// <param name="batch">Пакет заказов.</param>
    /// <param name="settings">Настройки количества повторов и паузы между ними.</param>
    /// <param name="cancellationToken">Токен отмены операции.</param>
    /// <returns>Задача отправки пакета заказов.</returns>
    private async Task SendWithRetry(
        IProducerService producer,
        IList<OrderCreateUpdateDto> batch,
        GeneratorOptions settings,
        CancellationToken cancellationToken)
    {
        for (var attempt = 0; attempt <= settings.MaxRetryCount; attempt++)
        {
            try
            {
                await producer.SendAsync(batch, cancellationToken);
                return;
            }
            catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
            {
                throw;
            }
            catch (Exception ex)
            {
                if (attempt == settings.MaxRetryCount)
                {
                    logger.LogError(ex, "Could not send a batch of {count} orders. Retry limit of {limit} reached.",
                        batch.Count, settings.MaxRetryCount);
                    throw;
                }

                logger.LogWarning(ex, "Could not send a batch of {count} orders. Retry {retry} of {limit} in {delay}s.",
                    batch.Count, attempt + 1, settings.MaxRetryCount, settings.RetryDelay);

                await Task.Delay(TimeSpan.FromSeconds(settings.RetryDelay), cancellationToken);
            }
        }
    }
}
