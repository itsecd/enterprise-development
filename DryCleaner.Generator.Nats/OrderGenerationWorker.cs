using System.Diagnostics;
using DryCleaner.Application.Contracts.Nats;
using NATS.Client.Core;

namespace DryCleaner.Generator.Nats;

/// <summary>
/// Принимает запросы API на генерацию заказов и отвечает несколькими сообщениями NATS
/// </summary>
internal sealed class OrderGenerationWorker(
    INatsConnection connection,
    IConfiguration configuration,
    ActivitySource activitySource,
    ILogger<OrderGenerationWorker> logger) : BackgroundService
{
    /// <inheritdoc />
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var batchSize = configuration.GetValue<int>("Generator:BatchSize");
        var payloadLimit = configuration.GetValue<int>("Generator:PayloadLimit");
        var waitTime = configuration.GetValue<int>("Generator:WaitTime");

        if (batchSize <= 0 || payloadLimit <= 0 || waitTime < 0)
        {
            throw new InvalidOperationException("Некорректная конфигурация генератора заказов.");
        }

        await foreach (var request in connection.SubscribeAsync<byte[]>(
            OrderStreamResponse.Subject, queueGroup: "drycleaner-generators",
            cancellationToken: stoppingToken))
        {
            if (string.IsNullOrEmpty(request.ReplyTo))
            {
                logger.LogWarning("В запросе заказов отсутствует адрес для ответов");
                continue;
            }

            using var activity = activitySource.StartActivity("GenerateOrders", ActivityKind.Consumer);
            activity?.SetTag("messaging.destination.name", OrderStreamResponse.Subject);
            activity?.SetTag("orders.count", payloadLimit);

            try
            {
                await SendBatchesAsync(request, batchSize, payloadLimit, waitTime, stoppingToken);
            }
            catch (NatsException ex)
            {
                activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                logger.LogError(ex, "Ошибка отправки партии заказов через NATS");
            }
        }
    }

    /// <summary>
    /// Отправляет партии в тему ответа текущего запроса
    /// </summary>
    private async Task SendBatchesAsync(
        NatsMsg<byte[]> request, int batchSize, int payloadLimit, int waitTime, CancellationToken token)
    {
        var remaining = payloadLimit;

        while (remaining > 0)
        {
            token.ThrowIfCancellationRequested();

            var orders = OrderGenerator.Generate(Math.Min(batchSize, remaining));
            remaining -= orders.Count;

            var response = new OrderStreamResponse(orders, remaining == 0);
            await request.ReplyAsync(response, cancellationToken: token);

            logger.LogInformation("Отправлено заказов: {Count}. Последняя партия: {IsFinal}",
                orders.Count, response.IsFinal);

            if (!response.IsFinal)
            {
                await Task.Delay(TimeSpan.FromSeconds(waitTime), token);
            }
        }
    }
}