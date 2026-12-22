using DryCleaner.Application.Contracts.Interfaces;
using DryCleaner.Application.Contracts.Nats;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using NATS.Client.Core;

namespace DryCleaner.Infrastructure.Nats;

/// <summary>
/// При запуске API запрашивает поток заказов и передаёт их прикладному сервису
/// </summary>
public sealed class OrderImportWorker(
    INatsConnection connection,
    IServiceScopeFactory scopeFactory,
    ILogger<OrderImportWorker> logger) : BackgroundService
{
    /// <inheritdoc />
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var saved = 0;
        var skipped = 0;
        var receivedFinalBatch = false;

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                var responses = connection.RequestManyAsync<byte[], OrderStreamResponse>(
                    OrderStreamResponse.Subject, [],
                    replyOpts: new()
                    {
                        ThrowIfNoResponders = true,
                        Timeout = Timeout.InfiniteTimeSpan,
                        IdleTimeout = TimeSpan.FromSeconds(30)
                    },
                    cancellationToken: stoppingToken);

                await foreach (var message in responses)
                {
                    message.EnsureSuccess();
                    var batch = message.Data ?? throw new InvalidOperationException("Пустой ответ генератора");

                    logger.LogInformation("Получено заказов: {Count}. Последняя партия: {IsFinal}",
                        batch.Orders.Count, batch.IsFinal);

                    await using var scope = scopeFactory.CreateAsyncScope();
                    var orderService = scope.ServiceProvider.GetRequiredService<IOrderService>();

                    foreach (var order in batch.Orders)
                    {
                        stoppingToken.ThrowIfCancellationRequested();

                        try
                        {
                            await orderService.CreateAsync(order);
                            saved++;
                        }
                        catch (KeyNotFoundException ex)
                        {
                            skipped++;
                            logger.LogWarning(ex,
                                "Пропущен заказ клиента {CustomerId} на изделие {ItemId}",
                                order.CustomerId, order.ItemId);
                        }
                    }

                    receivedFinalBatch = batch.IsFinal;
                    if (receivedFinalBatch)
                    {
                        break;
                    }
                }

                break;
            }
            catch (NatsNoRespondersException) when (saved == 0 && skipped == 0)
            {
                logger.LogWarning("Генератор ещё не подписался на запросы");
                await Task.Delay(TimeSpan.FromSeconds(1), stoppingToken);
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                return;
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Ошибка импорта заказов через NATS. Сохранено заказов: {Saved}", saved);
                return;
            }
        }

        if (receivedFinalBatch)
        {
            logger.LogInformation("Импорт заказов через NATS завершён. Сохранено: {Saved}, пропущено: {Skipped}",
                saved, skipped);
        }
        else
        {
            logger.LogWarning("Поток NATS завершился до последней партии. Сохранено заказов: {Saved}", saved);
        }
    }
}