using System.Text.Json;
using FoodDelivery.Contracts;
using FoodDelivery.Infrastructure;
using NATS.Client.Core;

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
                logger.LogInformation("Подключение к NATS установлено");
                delay = 1;
                await foreach (var message in connection.SubscribeAsync<byte[]>(
                    GeneratedDelivery.Subject, queueGroup: "delivery-api", cancellationToken: stoppingToken))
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

    private async Task HandleAsync(NatsMsg<byte[]> message, CancellationToken token)
    {
        try
        {
            var delivery = JsonSerializer.Deserialize<GeneratedDelivery>(message.Data);
            if (delivery is null || delivery.MessageId == Guid.Empty)
                throw new JsonException("Отсутствует идентификатор сообщения.");

            await using var scope = scopes.CreateAsyncScope();
            var importer = scope.ServiceProvider.GetRequiredService<DeliveryImporter>();
            await importer.ImportAsync(delivery, token);
            if (message.ReplyTo is not null)
                await message.ReplyAsync(delivery.MessageId.ToString(), cancellationToken: token);
        }
        catch (Exception exception) when (!token.IsCancellationRequested)
        {
            logger.LogError(exception, "Ошибка обработки заказа из NATS");
        }
    }
}
