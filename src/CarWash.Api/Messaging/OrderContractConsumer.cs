using System.ComponentModel.DataAnnotations;
using System.Text.Json;
using CarWash.Contracts.Interfaces;
using CarWash.Contracts.Messaging;
using NATS.Client.Core;
using NATS.Client.JetStream;
using NATS.Client.JetStream.Models;

namespace CarWash.Api.Messaging;

/// <summary>
/// Фоновая служба: получает контракты заказов из NATS JetStream и сохраняет их в базу данных
/// </summary>
/// <param name="connection">Подключение к NATS</param>
/// <param name="scopeFactory">Фабрика областей DI (сервисы работы с БД регистрируются как Scoped)</param>
/// <param name="logger">Логгер</param>
public class OrderContractConsumer(
    INatsConnection connection,
    IServiceScopeFactory scopeFactory,
    ILogger<OrderContractConsumer> logger) : BackgroundService
{
    private static readonly TimeSpan _minRetryDelay = TimeSpan.FromSeconds(1);
    private static readonly TimeSpan _maxRetryDelay = TimeSpan.FromSeconds(30);
    private static readonly TimeSpan _redeliveryDelay = TimeSpan.FromSeconds(5);

    /// <inheritdoc />
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var retryDelay = _minRetryDelay;

        // Любая ошибка (брокер недоступен, связь оборвалась) - ждём и пробуем снова,
        // пауза растёт вдвое при каждой неудаче, но не больше _maxRetryDelay
        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                await connection.ConnectAsync();

                var jetStream = new NatsJSContext(connection);
                await jetStream.CreateOrUpdateStreamAsync(
                    new StreamConfig(OrderMessaging.StreamName, [OrderMessaging.Subject])
                    {
                        MaxAge = TimeSpan.FromDays(1)
                    },
                    stoppingToken);

                var consumer = await jetStream.CreateOrUpdateConsumerAsync(
                    OrderMessaging.StreamName,
                    new ConsumerConfig(OrderMessaging.ConsumerName)
                    {
                        AckPolicy = ConsumerConfigAckPolicy.Explicit
                    },
                    stoppingToken);

                logger.LogInformation("Подключено к NATS, ожидаем контракты заказов");
                retryDelay = _minRetryDelay;

                await foreach (var message in consumer.ConsumeAsync<byte[]>(cancellationToken: stoppingToken))
                {
                    await HandleMessageAsync(message, stoppingToken);
                }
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

    private async Task HandleMessageAsync(INatsJSMsg<byte[]> message, CancellationToken cancellationToken)
    {
        try
        {
            var contract = OrderContractSerializer.Deserialize(message.Data ?? []);

            await using var scope = scopeFactory.CreateAsyncScope();
            var service = scope.ServiceProvider.GetRequiredService<IOrderContractService>();
            var orderId = await service.ImportAsync(contract);

            // Подтверждаем получение только после успешного сохранения в БД
            await message.AckAsync(cancellationToken: cancellationToken);
            logger.LogInformation("Сохранён заказ {OrderId} (автомобиль {LicensePlate})", orderId, contract.LicensePlate);
        }
        catch (Exception ex) when (ex is JsonException or ValidationException)
        {
            // Сообщение некорректно, повторная доставка не поможет - отбрасываем
            logger.LogError(ex, "Получен некорректный контракт, сообщение отброшено");
            await message.AckTerminateAsync(cancellationToken: cancellationToken);
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            // Например, БД временно недоступна - просим брокер доставить сообщение ещё раз позже
            logger.LogError(ex, "Не удалось сохранить заказ, повторная доставка через {Delay}", _redeliveryDelay);
            await message.NakAsync(delay: _redeliveryDelay, cancellationToken: cancellationToken);
        }
    }
}
