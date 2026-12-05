using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace FitnessClub.Generator;

/// <summary>
/// Фоновая служба генератора: циклически формирует пакеты контрактов
/// и отправляет их на API потоковым gRPC. После достижения
/// <see cref="GeneratorOptions.BatchCount"/> корректно завершает приложение.
/// </summary>
public sealed class GeneratorWorker(
    BookingGenerator generator,
    GrpcBookingPublisher publisher,
    IOptions<GeneratorOptions> options,
    IHostApplicationLifetime lifetime,
    ILogger<GeneratorWorker> logger) : BackgroundService
{
    /// <inheritdoc/>
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var settings = options.Value;
        logger.LogInformation(
            "Генератор запущен: адрес={Address}, размер пакета={Batch}, пакетов={Count}, интервал={Interval} с.",
            settings.ApiAddress, settings.BatchSize,
            settings.BatchCount == 0 ? "∞" : settings.BatchCount.ToString(),
            settings.IntervalSeconds);

        for (var sent = 0; settings.BatchCount == 0 || sent < settings.BatchCount; sent++)
        {
            var batch = generator.CreateBatch(settings.BatchSize, DateTime.UtcNow);
            try
            {
                await publisher.PublishAsync(batch, stoppingToken);
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Отправка пакета {Index} не удалась после всех повторов.", sent + 1);
            }

            if (settings.BatchCount == 0 || sent + 1 < settings.BatchCount)
                await Task.Delay(TimeSpan.FromSeconds(settings.IntervalSeconds), stoppingToken);
        }

        logger.LogInformation("Генератор завершил отправку пакетов. Останавливаю приложение.");
        lifetime.StopApplication();
    }
}
