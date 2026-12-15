using CarWash.Contracts.Messaging;
using Microsoft.Extensions.Options;
using NATS.Client.Core;
using NATS.Client.JetStream;
using NATS.Client.JetStream.Models;

namespace CarWash.Generator;

/// <summary>
/// Фоновая служба: периодически генерирует пачки контрактов и отправляет их в NATS JetStream
/// </summary>
/// <param name="connection">Подключение к NATS</param>
/// <param name="generator">Генератор контрактов</param>
/// <param name="options">Настройки генератора</param>
/// <param name="logger">Логгер</param>
public class OrderGeneratorWorker(
    INatsConnection connection,
    OrderContractGenerator generator,
    IOptions<GeneratorOptions> options,
    ILogger<OrderGeneratorWorker> logger) : BackgroundService
{
    private static readonly TimeSpan _minRetryDelay = TimeSpan.FromSeconds(1);
    private static readonly TimeSpan _maxRetryDelay = TimeSpan.FromSeconds(30);

    /// <inheritdoc />
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var settings = options.Value;
        var retryDelay = _minRetryDelay;

        // Любая ошибка (брокер недоступен, связь оборвалась) - ждём и пробуем снова,
        // пауза растёт вдвое при каждой неудаче, но не больше _maxRetryDelay
        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                await connection.ConnectAsync();

                // Поток создаётся и на стороне сервера (с теми же параметрами): так публикация
                // работает независимо от того, кто из сервисов запустился первым
                var jetStream = new NatsJSContext(connection);
                await jetStream.CreateOrUpdateStreamAsync(
                    new StreamConfig(OrderMessaging.StreamName, [OrderMessaging.Subject])
                    {
                        MaxAge = TimeSpan.FromDays(1)
                    },
                    stoppingToken);

                logger.LogInformation(
                    "Подключено к NATS, отправляем по {BatchSize} контрактов каждые {Interval} с",
                    settings.BatchSize,
                    settings.IntervalSeconds);
                retryDelay = _minRetryDelay;

                using var timer = new PeriodicTimer(TimeSpan.FromSeconds(Math.Max(1, settings.IntervalSeconds)));
                do
                {
                    foreach (var contract in generator.Generate(settings.BatchSize))
                    {
                        var ack = await jetStream.PublishAsync(
                            OrderMessaging.Subject,
                            OrderContractSerializer.Serialize(contract),
                            cancellationToken: stoppingToken);
                        ack.EnsureSuccess();

                        logger.LogInformation(
                            "Отправлен контракт: {Client}, {LicensePlate}, {Service}, бокс {Box}",
                            contract.ClientFullName,
                            contract.LicensePlate,
                            contract.ServiceName,
                            contract.BoxNumber);
                    }
                }
                while (await timer.WaitForNextTickAsync(stoppingToken));
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                break;
            }
            catch (Exception ex)
            {
                logger.LogWarning(ex, "Ошибка работы с NATS, повторная попытка через {Delay}", retryDelay);

                try
                {
                    await Task.Delay(retryDelay, stoppingToken);
                }
                catch (OperationCanceledException)
                {
                    break;
                }

                retryDelay = TimeSpan.FromSeconds(Math.Min(retryDelay.TotalSeconds * 2, _maxRetryDelay.TotalSeconds));
            }
        }
    }
}
