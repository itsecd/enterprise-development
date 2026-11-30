using Hotel.Application.Contracts.Bookings;
using Hotel.Generator.Generator;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace Hotel.Generator.Services;

/// <summary>
/// Генерирует и отправляет бронирования пакетами
/// </summary>
public class GeneratorService(
    IConfiguration configuration,
    IServiceScopeFactory scopeFactory,
    ILogger<GeneratorService> logger) : BackgroundService
{
    /// <inheritdoc/>
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var batchSize = ReadSetting("BatchSize", 1);
        var payloadLimit = ReadSetting("PayloadLimit", 1);
        var waitTime = TimeSpan.FromSeconds(ReadSetting("WaitTime", 0));

        logger.LogInformation("Генерация запущена. Лимит {PayloadLimit}, размер пакета {BatchSize}, пауза {WaitSeconds} сек.", payloadLimit, batchSize, waitTime.TotalSeconds);

        await using var scope = scopeFactory.CreateAsyncScope();
        var dataClient = scope.ServiceProvider.GetRequiredService<BookingDataClient>();
        var producer = scope.ServiceProvider.GetRequiredService<IProducerService>();

        var sentCount = 0;
        while (sentCount < payloadLimit)
        {
            stoppingToken.ThrowIfCancellationRequested();

            var (clientIds, roomIds) = await dataClient.GetIdsAsync(stoppingToken);
            var count = Math.Min(batchSize, payloadLimit - sentCount);
            var batch = new List<CreateBookingDto>(count);

            for (var i = 0; i < count; i++)
            {
                var booking = BookingGenerator.Generate(clientIds, roomIds);
                if (booking is null)
                {
                    logger.LogWarning("Генерация остановлена. Нет клиентов или номеров. Отправлено {SentCount} бронирований.", sentCount);
                    return;
                }

                batch.Add(booking);
            }

            await producer.SendAsync(batch, stoppingToken);
            sentCount += batch.Count;
            logger.LogInformation("Отправлен пакет из {BatchCount} бронирований. Всего {SentCount} из {PayloadLimit}.", batch.Count, sentCount, payloadLimit);

            if (sentCount < payloadLimit)
            {
                await Task.Delay(waitTime, stoppingToken);
            }
        }

        logger.LogInformation("Генерация завершена. Отправлено {SentCount} бронирований.", sentCount);
    }

    private int ReadSetting(string name, int min)
    {
        var value = configuration.GetSection("Generator")[name];
        if (!int.TryParse(value, out var result) || result < min)
        {
            throw new InvalidOperationException($"Настройка Generator:{name} должна быть целым числом не меньше {min}");
        }

        return result;
    }
}