using System.Text.Json;
using FoodDelivery.Contracts;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using NATS.Client.Core;

namespace FoodDelivery.Generator;

internal sealed class GeneratorWorker(
    INatsConnection connection,
    IConfiguration configuration,
    ILogger<GeneratorWorker> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var interval = configuration.GetValue("Generator:IntervalSeconds", 10);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(interval);

        while (!stoppingToken.IsCancellationRequested)
        {
            var delivery = DeliveryFactory.Create();
            await SendAsync(delivery, stoppingToken);
            await Task.Delay(TimeSpan.FromSeconds(interval), stoppingToken);
        }
    }

    private async Task SendAsync(GeneratedDelivery delivery, CancellationToken token)
    {
        var payload = JsonSerializer.SerializeToUtf8Bytes(delivery);
        var delay = 1;
        while (!token.IsCancellationRequested)
        {
            try
            {
                await connection.ConnectAsync();
                var response = await connection.RequestAsync<byte[], string>(
                    GeneratedDelivery.Subject, payload,
                    replyOpts: new NatsSubOpts { Timeout = TimeSpan.FromSeconds(15) },
                    cancellationToken: token);

                if (response.Data == delivery.MessageId.ToString())
                {
                    logger.LogInformation("Сервер сохранил заказ {MessageId}", delivery.MessageId);
                    return;
                }
            }
            catch (Exception exception) when (!token.IsCancellationRequested)
            {
                logger.LogWarning(exception, "Нет подтверждения для {MessageId}. Повтор через {Delay} с",
                    delivery.MessageId, delay);
            }

            await Task.Delay(TimeSpan.FromSeconds(delay), token);
            delay = Math.Min(delay * 2, 30);
        }
    }
}
