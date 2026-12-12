using Microsoft.Extensions.Options;
using Vet.Generator.Application;
using Vet.Generator.Kafka.Infrastructure;

namespace Vet.Generator.Kafka;

/// <summary>
/// Фоновая служба генерации и отправки записей
/// </summary>
/// <param name="generator">Сервис генерации пакетов</param>
/// <param name="producer">Kafka producer</param>
/// <param name="options">Настройки генерации</param>
/// <param name="logger">Логгер службы</param>
public sealed class AppointmentGeneratorWorker(
    IGeneratorService generator,
    VetKafkaProducer producer,
    IOptions<GeneratorOptions> options,
    ILogger<AppointmentGeneratorWorker> logger) : BackgroundService
{
    /// <summary>
    /// Запускает цикл генерации и отправки пакетов
    /// </summary>
    /// <param name="stoppingToken">Токен остановки приложения</param>
    /// <returns>Асинхронная задача фоновой службы</returns>
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            var batch = generator.GenerateBatch().ToList();
            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    await producer.SendAsync(batch, stoppingToken);
                    break;
                }
                catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
                {
                    return;
                }
                catch (Exception exception)
                {
                    logger.LogWarning(exception, "Kafka is unavailable. Retrying the same batch in 5 seconds");
                    await Task.Delay(TimeSpan.FromSeconds(5), stoppingToken);
                }
            }

            logger.LogInformation("Generated a batch of {Count} appointments", batch.Count);
            await Task.Delay(TimeSpan.FromSeconds(options.Value.IntervalSeconds), stoppingToken);
        }
    }
}
