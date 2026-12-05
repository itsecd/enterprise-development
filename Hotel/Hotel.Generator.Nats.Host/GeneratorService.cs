using Hotel.Application.Contracts.Bookings;

namespace Hotel.Generator.Nats.Host;

/// <summary>
/// Генерирует и отправляет бронирования пакетами
/// </summary>
/// <param name="configuration">Настройки генерации</param>
/// <param name="scopeFactory">Создаёт область DI для получения отправителя</param>
/// <param name="logger">Журнал генерации</param>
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
        var clientIds = ReadIds("ClientIds");
        var roomIds = ReadIds("RoomIds");

        logger.LogInformation(
            "Генерация запущена, лимит {PayloadLimit}, размер пакета {BatchSize}, пауза {WaitSeconds} с",
            payloadLimit, batchSize, waitTime.TotalSeconds);

        await using var scope = scopeFactory.CreateAsyncScope();
        var producer = scope.ServiceProvider.GetRequiredService<IProducerService>();

        var sentCount = 0;
        while (sentCount < payloadLimit)
        {
            stoppingToken.ThrowIfCancellationRequested();

            var count = Math.Min(batchSize, payloadLimit - sentCount);
            var batch = new List<CreateBookingDto>(count);

            for (var i = 0; i < count; i++)
            {
                batch.Add(BookingGenerator.Generate(clientIds, roomIds));
            }

            await producer.SendAsync(batch, stoppingToken);
            sentCount += batch.Count;

            logger.LogInformation(
                "Отправлен пакет из {BatchCount} бронирований, всего {SentCount} из {PayloadLimit}",
                batch.Count, sentCount, payloadLimit);

            if (sentCount < payloadLimit)
            {
                await Task.Delay(waitTime, stoppingToken);
            }
        }

        logger.LogInformation("Генерация завершена, отправлено {SentCount} бронирований", sentCount);
    }

    private int ReadSetting(string name, int min)
    {
        var value = configuration.GetSection("Generator")[name];

        if (!int.TryParse(value, out var result) || result < min)
        {
            throw new InvalidOperationException(
                $"Настройка Generator:{name} должна быть целым числом не меньше {min}");
        }

        return result;
    }

    private int[] ReadIds(string name)
    {
        var ids = configuration.GetSection($"Generator:{name}").Get<int[]>();

        if (ids is not { Length: > 0 } || ids.Any(id => id <= 0))
        {
            throw new InvalidOperationException(
                $"Настройка Generator:{name} должна содержать положительные идентификаторы");
        }

        return ids;
    }
}
