using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using VetClinic.Generator.Generator;
using VetClinic.Generator.Services;
/// <summary>
/// Служба генерации и отправки данных по запросу
/// </summary>
/// <param name="configuration">Конфигурация</param>
/// <param name="generator">Генератор данных</param>
/// <param name="producer">Продюсер, который передаёт данные клиенту</param>
/// <param name="logger">Логгер</param>
public class GeneratorService(
    IConfiguration configuration,
    AppointmentGenerator generator,
    IProducerService producer,
    ILogger<GeneratorService> logger)
{
    private readonly int _batchSize = configuration.GetValue<int>("Generator:BatchSize", 5);
    private readonly int _waitTime = configuration.GetValue<int>("Generator:WaitTime", 1);

    public async Task<int> GenerateAndSendAsync(int totalCount, CancellationToken ct = default)
    {
        var sent = 0;
        while (sent < totalCount)
        {
            var currentBatch = Math.Min(_batchSize, totalCount - sent);
            var items = generator.Generate(currentBatch);

            await producer.SendBatchAsync(items, ct);
            sent += currentBatch;

            if (sent < totalCount && _waitTime > 0)
            {
                await Task.Delay(TimeSpan.FromSeconds(_waitTime), ct);
            }
        }

        logger.LogInformation("По запросу сгенерировано и отправлено в JetStream {Total} записей", sent);
        return sent;
    }
}
