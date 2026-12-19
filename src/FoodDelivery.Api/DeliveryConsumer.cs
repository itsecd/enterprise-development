using System.Text.Json;
using FoodDelivery.Contracts;
using FoodDelivery.Infrastructure;
using NATS.Client.Core;
using NATS.Client.JetStream;
using NATS.Client.JetStream.Models;

namespace FoodDelivery.Api;

internal sealed class DeliveryConsumer(
    INatsConnection connection,
    IServiceScopeFactory scopes,
    ILogger<DeliveryConsumer> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var delay = 1;
        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                await connection.ConnectAsync();
                var jetStream = new NatsJSContext(connection);
                var stream = await jetStream.CreateStreamAsync(new StreamConfig("DELIVERIES", [GeneratedDelivery.Subject])
                {
                    Storage = StreamConfigStorage.File,
                    Retention = StreamConfigRetention.Workqueue
                }, stoppingToken);
                var consumer = await stream.CreateOrUpdateConsumerAsync(new ConsumerConfig("delivery-api")
                {
                    AckPolicy = ConsumerConfigAckPolicy.Explicit,
                    MaxAckPending = 1
                }, stoppingToken);

                logger.LogInformation("Подписка на заказы в JetStream установлена");
                delay = 1;
                await foreach (var message in consumer.ConsumeAsync<byte[]>(cancellationToken: stoppingToken))
                {
                    await HandleAsync(message, stoppingToken);
                }
            }
            catch (Exception exception) when (!stoppingToken.IsCancellationRequested)
            {
                logger.LogWarning(exception, "Ошибка подключения к NATS. Повтор через {Delay} с", delay);
            }

            await Task.Delay(TimeSpan.FromSeconds(delay), stoppingToken);
            delay = Math.Min(delay * 2, 30);
        }
    }

    private async Task HandleAsync(INatsJSMsg<byte[]> message, CancellationToken token)
    {
        try
        {
            var delivery = JsonSerializer.Deserialize<GeneratedDelivery>(message.Data);
            if (delivery is null || delivery.MessageId == Guid.Empty)
                throw new JsonException("Отсутствует идентификатор сообщения.");

            await using var scope = scopes.CreateAsyncScope();
            var importer = scope.ServiceProvider.GetRequiredService<DeliveryImporter>();
            await importer.ImportAsync(delivery, token);
            await message.AckAsync(cancellationToken: token);
        }
        catch (JsonException exception)
        {
            logger.LogError(exception, "Некорректный контракт заказа");
            await message.AckTerminateAsync(cancellationToken: token);
        }
        catch (Exception exception) when (!token.IsCancellationRequested)
        {
            logger.LogError(exception, "Не удалось обработать заказ. JetStream повторит доставку");
            await message.NakAsync(new AckOpts { NakDelay = TimeSpan.FromSeconds(5) }, token);
        }
    }
}
