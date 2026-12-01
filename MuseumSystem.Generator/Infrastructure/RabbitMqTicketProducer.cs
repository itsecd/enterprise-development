using System.Text.Json;
using MuseumSystem.Contracts.Models;
using RabbitMQ.Client;

namespace MuseumSystem.Generator.Infrastructure;

/// <summary>
/// Продюсер RabbitMQ для отправки пачек контрактов билетов
/// </summary>
/// <param name="connectionProvider">Поставщик соединения с брокером</param>
/// <param name="configuration">Конфигурация приложения</param>
/// <param name="logger">Логгер</param>
public class RabbitMqTicketProducer(
    RabbitMqConnectionProvider connectionProvider,
    IConfiguration configuration,
    ILogger<RabbitMqTicketProducer> logger) : IProducerService
{
    private readonly string _exchangeName = configuration["RabbitMQ:ExchangeName"]
        ?? throw new InvalidOperationException("RabbitMQ:ExchangeName не найден в конфигурации");

    private readonly string _queueName = configuration["RabbitMQ:QueueName"]
        ?? throw new InvalidOperationException("RabbitMQ:QueueName не найден в конфигурации");

    private readonly string _routingKey = configuration["RabbitMQ:RoutingKey"]
        ?? throw new InvalidOperationException("RabbitMQ:RoutingKey не найден в конфигурации");

    /// <inheritdoc />
    public async Task SendAsync(IList<TicketCreateRequest> batch, CancellationToken cancellationToken)
    {
        logger.LogInformation(
            "Отправка пачки из {Count} билетов в exchange {Exchange}",
            batch.Count, _exchangeName);

        var connection = await connectionProvider.GetConnectionAsync(cancellationToken);

        await using var channel = await connection.CreateChannelAsync(cancellationToken: cancellationToken);

        await DeclareTopologyAsync(channel, cancellationToken);

        var payload = JsonSerializer.SerializeToUtf8Bytes(batch.ToList());

        await channel.BasicPublishAsync(
            exchange: _exchangeName,
            routingKey: _routingKey,
            mandatory: false,
            basicProperties: new BasicProperties { DeliveryMode = DeliveryModes.Persistent },
            body: payload,
            cancellationToken: cancellationToken);

        logger.LogInformation(
            "Пачка из {Count} билетов отправлена (routingKey={RoutingKey})",
            batch.Count, _routingKey);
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
}