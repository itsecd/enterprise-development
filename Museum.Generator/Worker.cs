using System.Text.Json;
using Confluent.Kafka;
using Microsoft.Extensions.Options;

namespace Museum.Generator;

/// <summary>
/// Генерирует билеты и отправляет их в Kafka
/// </summary>
public sealed class Worker(
    TicketContractGenerator generator,
    IProducer<string, string> producer,
    IOptions<GeneratorOptions> options,
    ILogger<Worker> logger) : BackgroundService
{
    private const string Topic = "museum-tickets";
    private static readonly TimeSpan RetryDelay = TimeSpan.FromSeconds(3);

    /// <summary>
    /// Отправляет сгенерированные билеты до остановки приложения
    /// </summary>
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            var contract = generator.Generate();
            var message = new Message<string, string>
            {
                Key = Guid.NewGuid().ToString("N"),
                Value = JsonSerializer.Serialize(contract)
            };

            while (true)
            {
                try
                {
                    await producer.ProduceAsync(Topic, message, stoppingToken);

                    logger.LogInformation(
                        "Билет {MessageKey} на экскурсию {TourId} отправлен в Kafka",
                        message.Key, contract.TourId);

                    break;
                }
                catch (ProduceException<string, string> ex)
                    when (!ex.Error.IsFatal &&
                          ex.Error.Code is ErrorCode.Local_MsgTimedOut
                              or ErrorCode.Local_QueueFull)
                {
                    logger.LogWarning(ex,
                        "Повторяем отправку билета {MessageKey} через 3 секунды",
                        message.Key);

                    await Task.Delay(RetryDelay, stoppingToken);
                }
            }

            await Task.Delay(options.Value.IntervalMilliseconds, stoppingToken);
        }
    }
}
