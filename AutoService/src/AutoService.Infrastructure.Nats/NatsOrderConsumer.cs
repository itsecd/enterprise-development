using AutoService.Contracts.Messaging;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using NATS.Client.Core;
using NATS.Client.JetStream;
using NATS.Client.JetStream.Models;

namespace AutoService.Infrastructure.Nats;

/// <summary>
/// Фоновая служба API: получает заказы из NATS JetStream и передаёт их на сохранение
/// </summary>
/// <param name="connection">Подключение к NATS</param>
/// <param name="scopeFactory">Фабрика областей для сервисов, которые живут в рамках одного сообщения</param>
/// <param name="logger">Логгер</param>
public class NatsOrderConsumer(
    INatsConnection connection,
    IServiceScopeFactory scopeFactory,
    ILogger<NatsOrderConsumer> logger) : BackgroundService
{
    /// <summary>
    /// Имя постоянного консьюмера: после перезапуска API чтение продолжается с неподтверждённых сообщений
    /// </summary>
    private const string ConsumerName = "autoservice-api";

    /// <summary>
    /// Сколько раз брокер доставляет сообщение, которое не удалось обработать
    /// </summary>
    private const int MaxDeliveries = 5;

    private static readonly TimeSpan _reconnectDelay = TimeSpan.FromSeconds(2);

    private static readonly TimeSpan _redeliveryDelay = TimeSpan.FromSeconds(5);

    /// <inheritdoc />
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var jetStream = new NatsJSContext(connection);

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                var consumer = await CreateConsumerAsync(jetStream, stoppingToken);
                logger.LogInformation("Подключились к потоку {Stream}, ждём заказы", OrderMessaging.StreamName);

                await foreach (var message in consumer.ConsumeAsync<byte[]>(cancellationToken: stoppingToken))
                {
                    await ProcessAsync(message, stoppingToken);
                }
            }
            catch (Exception exception) when (!stoppingToken.IsCancellationRequested)
            {
                // Брокер недоступен или чтение прервалось. Подключаемся заново, чтобы приём заказов не остановился
                logger.LogWarning(exception, "Ошибка при чтении заказов из NATS. Повтор через {Delay} с",
                    _reconnectDelay.TotalSeconds);
                await Task.Delay(_reconnectDelay, stoppingToken);
            }
        }
    }

    /// <summary>
    /// Создаёт поток и постоянного консьюмера, если их ещё нет
    /// </summary>
    /// <param name="jetStream">Контекст JetStream</param>
    /// <param name="cancellationToken">Токен отмены</param>
    private static async Task<INatsJSConsumer> CreateConsumerAsync(NatsJSContext jetStream,
        CancellationToken cancellationToken)
    {
        var streamConfig = new StreamConfig(OrderMessaging.StreamName, [OrderMessaging.Subject])
        {
            MaxAge = OrderMessaging.StreamMaxAge
        };
        await jetStream.CreateOrUpdateStreamAsync(streamConfig, cancellationToken);

        var consumerConfig = new ConsumerConfig(ConsumerName)
        {
            AckPolicy = ConsumerConfigAckPolicy.Explicit,
            MaxDeliver = MaxDeliveries
        };

        return await jetStream.CreateOrUpdateConsumerAsync(OrderMessaging.StreamName, consumerConfig,
            cancellationToken);
    }

    /// <summary>
    /// Обрабатывает сообщение и сообщает брокеру результат: сохранённый заказ подтверждается,
    /// отклонённый снимается с доставки, при сбое сообщение возвращается на повтор
    /// </summary>
    /// <param name="message">Сообщение с заказом</param>
    /// <param name="cancellationToken">Токен отмены</param>
    private async Task ProcessAsync(INatsJSMsg<byte[]> message, CancellationToken cancellationToken)
    {
        OrderMessageResult result;
        try
        {
            await using var scope = scopeFactory.CreateAsyncScope();
            var handler = scope.ServiceProvider.GetRequiredService<OrderMessageHandler>();
            result = await handler.HandleAsync(message.Data ?? [], cancellationToken);
        }
        catch (Exception exception) when (!cancellationToken.IsCancellationRequested)
        {
            var delivery = message.Metadata?.NumDelivered ?? 0;
            if (delivery >= MaxDeliveries)
            {
                logger.LogError(exception,
                    "Заказ из NATS не сохранён после {MaxDeliveries} доставок, сообщение {Sequence} снято с доставки",
                    MaxDeliveries, message.Metadata?.Sequence.Stream);
                await message.AckTerminateAsync(cancellationToken: cancellationToken);
                return;
            }

            logger.LogWarning(exception,
                "Не удалось сохранить заказ из NATS (доставка {Delivery} из {MaxDeliveries}), будет повтор",
                delivery, MaxDeliveries);
            await message.NakAsync(delay: _redeliveryDelay, cancellationToken: cancellationToken);
            return;
        }

        if (result == OrderMessageResult.Saved)
        {
            await message.AckAsync(cancellationToken: cancellationToken);
        }
        else
        {
            // Повторная доставка отклонённого заказа дала бы тот же результат
            await message.AckTerminateAsync(cancellationToken: cancellationToken);
        }
    }
}
