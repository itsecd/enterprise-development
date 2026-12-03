using DryCleaner.Application.Contracts.Order;
using DryCleaner.Application.Contracts.ServiceInterfaces;
using DryCleaner.Infrastructure.RabbitMq.Options;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using System.Text.Json;

namespace DryCleaner.Infrastructure.RabbitMq;

/// <summary>
/// Служба для получения и сохранения заказов из очереди RabbitMQ.
/// </summary>
/// <param name="connection">Подключение к брокеру сообщений.</param>
/// <param name="scopeFactory">Фабрика областей зависимостей.</param>
/// <param name="options">Настройки получения заказов.</param>
/// <param name="logger">Логгер для записи событий получателя.</param>
public class DryCleanerRabbitMqConsumer(
    IConnection connection,
    IServiceScopeFactory scopeFactory,
    IOptions<RabbitMqOptions> options,
    ILogger<DryCleanerRabbitMqConsumer> logger) : BackgroundService
{
    /// <summary>
    /// Подписывается на очередь заказов до остановки приложения.
    /// </summary>
    /// <param name="stoppingToken">Токен остановки приложения.</param>
    /// <returns>Задача получения заказов.</returns>
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var settings = options.Value;

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                await using var channel = await connection.CreateChannelAsync(cancellationToken: stoppingToken);

                await channel.QueueDeclareAsync(
                    queue: settings.QueueName,
                    durable: true,
                    exclusive: false,
                    autoDelete: false,
                    cancellationToken: stoppingToken);

                await channel.BasicQosAsync(
                    prefetchSize: 0,
                    prefetchCount: 1,
                    global: false,
                    cancellationToken: stoppingToken);

                var consumer = new AsyncEventingBasicConsumer(channel);
                consumer.ReceivedAsync += (_, args) => ReceiveMessage(channel, args, stoppingToken);

                await channel.BasicConsumeAsync(
                    queue: settings.QueueName,
                    autoAck: false,
                    consumer: consumer,
                    cancellationToken: stoppingToken);

                logger.LogInformation("Began listening to queue {queue}.", settings.QueueName);

                await Task.Delay(Timeout.Infinite, stoppingToken);
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                logger.LogInformation("Stopped listening to queue {queue}.", settings.QueueName);
                return;
            }
            catch (Exception ex)
            {
                logger.LogWarning(ex, "Could not start listening to queue {queue}. Retrying in {delay}s.",
                    settings.QueueName, settings.RetryDelay);

                await Task.Delay(TimeSpan.FromSeconds(settings.RetryDelay), stoppingToken);
            }
        }
    }

    /// <summary>
    /// Обрабатывает заказы сообщения по одному и подтверждает завершение обработки.
    /// </summary>
    /// <param name="channel">Канал получения сообщения.</param>
    /// <param name="args">Данные полученного сообщения.</param>
    /// <param name="stoppingToken">Токен остановки приложения.</param>
    /// <returns>Задача обработки сообщения.</returns>
    private async Task ReceiveMessage(IChannel channel, BasicDeliverEventArgs args, CancellationToken stoppingToken)
    {
        var settings = options.Value;

        try
        {
            stoppingToken.ThrowIfCancellationRequested();

            var items = JsonSerializer.Deserialize<List<JsonElement>>(args.Body.Span)
                ?? throw new FormatException("Unable to parse orders from message body.");

            var contracts = new List<OrderCreateUpdateDto>();

            foreach (var item in items)
            {
                stoppingToken.ThrowIfCancellationRequested();

                try
                {
                    var contract = item.Deserialize<OrderCreateUpdateDto>()
                        ?? throw new JsonException("Order data is missing.");

                    contracts.Add(contract);
                }
                catch (JsonException ex)
                {
                    logger.LogWarning("An order from {queue} was skipped. Reason: {reason}",
                        settings.QueueName, ex.Message);
                }
            }

            await using var scope = scopeFactory.CreateAsyncScope();
            var orderService = scope.ServiceProvider.GetRequiredService<IOrderService>();

            var saved = await orderService.ReceiveContractList(contracts, stoppingToken);

            await channel.BasicAckAsync(args.DeliveryTag, multiple: false, cancellationToken: stoppingToken);

            logger.LogInformation("A batch from {queue} was processed. Saved: {saved}, skipped: {skipped}.",
                settings.QueueName, saved, items.Count - saved);
        }
        catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
        {
        }
        catch (Exception ex) when (ex is JsonException or FormatException)
        {
            logger.LogWarning(ex, "An invalid message from {queue} was rejected.", settings.QueueName);

            await channel.BasicNackAsync(args.DeliveryTag, multiple: false, requeue: false,
                cancellationToken: stoppingToken);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "An error occurred while processing a message from {queue}. Retrying in {delay}s.",
                settings.QueueName, settings.RetryDelay);

            await Task.Delay(TimeSpan.FromSeconds(settings.RetryDelay), stoppingToken);
            await channel.BasicNackAsync(args.DeliveryTag, multiple: false, requeue: true,
                cancellationToken: stoppingToken);
        }
    }
}
