using Microsoft.Extensions.Options;
using MuseumSystem.Generator.Domain;
using MuseumSystem.Generator.Infrastructure;
using MuseumSystem.Generator.Options;

namespace MuseumSystem.Generator.Application;

/// <summary>
/// Фоновая служба генерации и отправки контрактов билетов
/// Авто генерация выполняется только при включенной настройке RunOnStartup
/// </summary>
/// <param name="options">Настройки генератора</param>
/// <param name="producer">Служба отправки контрактов</param>
/// <param name="logger">Логгер</param>
public class TicketGeneratorService(
    IOptions<GeneratorOptions> options,
    IProducerService producer,
    ILogger<TicketGeneratorService> logger) : BackgroundService
{
    /// <inheritdoc />
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var settings = options.Value;

        if (!settings.RunOnStartup)
        {
            logger.LogInformation(
                "Автоматическая генерация отключена (Generator:RunOnStartup = false). " +
                "Запуск доступен через GET /api/generator");
            return;
        }

        logger.LogInformation(
            "Генератор запущен: batchSize={BatchSize}, payloadLimit={PayloadLimit}, waitTime={WaitTime} с",
            settings.BatchSize, settings.PayloadLimit, settings.WaitTimeSeconds);

        try
        {
            var sent = 0;

            while (sent < settings.PayloadLimit && !stoppingToken.IsCancellationRequested)
            {
                var batch = TicketGenerator.GenerateBatch(
                    Math.Min(settings.BatchSize, settings.PayloadLimit - sent),
                    settings.MaxExcursionId,
                    settings.MaxVisitorId);

                await producer.SendAsync(batch, stoppingToken);
                sent += batch.Count;

                logger.LogInformation("Отправлено {Sent} из {Limit} билетов", sent, settings.PayloadLimit);

                if (sent < settings.PayloadLimit)
                    await Task.Delay(TimeSpan.FromSeconds(settings.WaitTimeSeconds), stoppingToken);
            }

            logger.LogInformation("Генератор завершил работу: отправлено {Sent} билетов", sent);
        }
        catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
        {
            logger.LogInformation("Генерация остановлена");
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Генератор остановлен из-за ошибки");
        }
    }
}