using DryCleaner.Application.Contracts.Nats;
using DryCleaner.Generator.Nats.Domain;
using NATS.Client.Core;

namespace DryCleaner.Generator.Nats.Presentation;

/// <summary>
/// Принимает запросы API на генерацию заказов и отвечает несколькими сообщениями NATS
/// </summary>
public sealed class DryCleanerNatsServer(
    INatsConnection connection,
    IConfiguration configuration,
    ILogger<DryCleanerNatsServer> logger) : BackgroundService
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

            try
            {
                await GetOrdersStreamAsync(request, batchSize, payloadLimit, waitTime, stoppingToken);
            }
            catch (NatsException ex)
            {
                logger.LogError(ex, "Ошибка отправки партии заказов через NATS");
            }
        }
    }

    /// <summary>
    /// Отправляет партии в тему ответа текущего запроса
    /// </summary>
    private static async Task GetOrdersStreamAsync(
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

            if (!response.IsFinal)
            {
                await Task.Delay(TimeSpan.FromSeconds(waitTime), token);
            }
        }
    }
}