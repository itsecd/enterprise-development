using System.Text.Json;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using MuseumSystem.Contracts.Interfaces;
using MuseumSystem.Contracts.Models;
using RabbitMQ.Client;

namespace MuseumSystem.Infrastructure.RabbitMq;

/// <summary>
/// Консьюмер RabbitMQ для приема пачек контрактов билетов.
/// При недоступности брокера подключение повтор с паузой
/// </summary>
/// <param name="connectionProvider">Поставщик соединения с брокером</param>
/// <param name="scopeFactory">Фабрика scope для получения сервиса приема пачки</param>
/// <param name="configuration">Конфигурация приложения</param>
/// <param name="logger">Логгер</param>
public class RabbitMqTicketConsumer(
    RabbitMqConnectionProvider connectionProvider,
    IServiceScopeFactory scopeFactory,
    IConfiguration configuration,
    ILogger<RabbitMqTicketConsumer> logger) : BackgroundService
{
    private readonly string _exchangeName = configuration["RabbitMQ:ExchangeName"]
        ?? throw new InvalidOperationException("RabbitMQ:ExchangeName не найден в конфигурации");

    private readonly string _queueName = configuration["RabbitMQ:QueueName"]
        ?? throw new InvalidOperationException("RabbitMQ:QueueName не найден в конфигурации");

    private readonly string _routingKey = configuration["RabbitMQ:RoutingKey"]
        ?? throw new InvalidOperationException("RabbitMQ:RoutingKey не найден в конфигурации");

    private static readonly TimeSpan _retryDelay = TimeSpan.FromSeconds(5);

    private static readonly JsonSerializerOptions _jsonOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    /// <inheritdoc />
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        logger.LogInformation("Консьюмер запущен, очередь: {Queue}", _queueName);

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                var connection = await connectionProvider.GetConnectionAsync(stoppingToken);
                await using var channel = await connection.CreateChannelAsync(cancellationToken: stoppingToken);

                await DeclareTopologyAsync(channel, stoppingToken);

                var consumer = new TicketBatchConsumer(channel, scopeFactory, logger);
                await channel.BasicConsumeAsync(
                    queue: _queueName,
                    autoAck: false,
                    consumer: consumer,
                    cancellationToken: stoppingToken);

                // Канал живет пока приложение не остановится
                await Task.Delay(Timeout.InfiniteTimeSpan, stoppingToken);
                return;
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                logger.LogInformation("Консьюмер остановлен");
                return;
            }
            catch (Exception ex)
            {
                logger.LogWarning(
                    ex,
                    "Очередь {Queue} недоступна, повтор через {Delay} с",
                    _queueName, _retryDelay.TotalSeconds);

                await Task.Delay(_retryDelay, stoppingToken);
            }
        }
    }

    /// <summary>
    /// Объявляет топологию: topic exchange, durable queue и привязку очереди к exchange
    /// </summary>
    /// <param name="channel">Канал брокера</param>
    /// <param name="cancellationToken">Токен отмены</param>
    private async Task DeclareTopologyAsync(IChannel channel, CancellationToken cancellationToken)
    {
        await channel.ExchangeDeclareAsync(
            exchange: _exchangeName,
            type: ExchangeType.Topic,
            durable: true,
            cancellationToken: cancellationToken);

        await channel.QueueDeclareAsync(
            queue: _queueName,
            durable: true,
            exclusive: false,
            autoDelete: false,
            cancellationToken: cancellationToken);

        await channel.QueueBindAsync(
            queue: _queueName,
            exchange: _exchangeName,
            routingKey: _routingKey,
            cancellationToken: cancellationToken);
    }

    /// <summary>
    /// Обработчик сообщений очереди
    /// </summary>
    private class TicketBatchConsumer(
        IChannel channel,
        IServiceScopeFactory scopeFactory,
        ILogger logger) : AsyncDefaultBasicConsumer(channel)
    {
        /// <inheritdoc />
        public override async Task HandleBasicDeliverAsync(
            string consumerTag,
            ulong deliveryTag,
            bool redelivered,
            string exchange,
            string routingKey,
            IReadOnlyBasicProperties properties,
            ReadOnlyMemory<byte> body,
            CancellationToken cancellationToken = default)
        {
            try
            {
                var batch = JsonSerializer.Deserialize<IList<TicketCreateRequest>>(
                    body.Span, _jsonOptions) ?? [];

                using var scope = scopeFactory.CreateScope();
                var receiver = scope.ServiceProvider.GetRequiredService<ITicketBatchReceiver>();
                var result = await receiver.ReceiveBatchAsync(batch, cancellationToken);

                logger.LogInformation(
                    "Принята пачка из {Total} билетов, сохранено {Saved}, отсеяно {Rejected}",
                    batch.Count, result.Saved, result.Rejected.Count);

                foreach (var rejected in result.Rejected)
                {
                    logger.LogWarning(
                        "Билет пропущен (ExcursionId={ExcursionId}, VisitorId={VisitorId}): {Reason}",
                        rejected.Ticket.ExcursionId, rejected.Ticket.VisitorId, rejected.Reason);
                }

                await TryAckAsync(deliveryTag, cancellationToken);
            }
            catch (Exception ex)
            {
                logger.LogError(
                    ex,
                    "Ошибка обработки сообщения (routingKey={RoutingKey}); сообщение не возвращается в очередь",
                    routingKey);

                await TryNackAsync(deliveryTag, cancellationToken);
            }
        }

        /// <summary>
        /// Подтверждает обработку сообщения, если канал еще открыт
        /// </summary>
        /// <param name="deliveryTag">Идентификатор доставки</param>
        /// <param name="cancellationToken">Токен отмены</param>
        private async Task TryAckAsync(ulong deliveryTag, CancellationToken cancellationToken)
        {
            if (Channel is not { IsOpen: true })
            {
                logger.LogWarning(
                    "Канал RabbitMQ закрыт, подтверждение сообщения {DeliveryTag} не отправлено",
                    deliveryTag);
                return;
            }

            try
            {
                await Channel.BasicAckAsync(deliveryTag, multiple: false, cancellationToken);
            }
            catch (Exception ex)
            {
                // Канал мог закрыться между проверкой и вызовом
                logger.LogWarning(ex, "Не удалось подтвердить сообщение {DeliveryTag}", deliveryTag);
            }
        }

        /// <summary>
        /// Отклоняет сообщение без возврата в очередь, если канал еще открыт
        /// </summary>
        /// <param name="deliveryTag">Идентификатор доставки</param>
        /// <param name="cancellationToken">Токен отмены</param>
        private async Task TryNackAsync(ulong deliveryTag, CancellationToken cancellationToken)
        {
            if (Channel is not { IsOpen: true })
            {
                logger.LogWarning(
                    "Канал RabbitMQ закрыт, отказ от сообщения {DeliveryTag} не отправлен",
                    deliveryTag);
                return;
            }

            try
            {
                await Channel.BasicNackAsync(deliveryTag, multiple: false, requeue: false, cancellationToken);
            }
            catch (Exception ex)
            {
                // Канал мог закрыться между проверкой и вызовом
                logger.LogWarning(ex, "Не удалось отклонить сообщение {DeliveryTag}", deliveryTag);
            }
        }
    }
}