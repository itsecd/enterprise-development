using System.Text.Json;
using FoodDelivery.Application.Contracts.DTOs;
using RabbitMQ.Client;

namespace FoodDelivery.Generator.RabbitMq;

/// <summary>
/// Сериализует заказы в JSON и публикует их в RabbitMQ
/// </summary>
/// <param name="connection">Подключение к брокеру RabbitMQ</param>
/// <param name="configuration">Конфигурация обменника, очереди и ключа маршрутизации</param>
public sealed class RabbitMqOrderPublisher(
    IConnection connection,
    IConfiguration configuration) : IOrderPublisher
{
    private readonly string _exchangeName = configuration["RabbitMQ:ExchangeName"]
        ?? throw new InvalidOperationException("Требуется настройка RabbitMQ:ExchangeName");

    private readonly string _queueName = configuration["RabbitMQ:QueueName"]
        ?? throw new InvalidOperationException("Требуется настройка RabbitMQ:QueueName");

    private readonly string _routingKey = configuration["RabbitMQ:RoutingKey"]
        ?? throw new InvalidOperationException("Требуется настройка RabbitMQ:RoutingKey");

    /// <inheritdoc />
    public async Task PublishAsync(
        IReadOnlyList<GeneratedOrderDto> orders,
        CancellationToken cancellationToken)
    {
        var channelOptions = new CreateChannelOptions(
            publisherConfirmationsEnabled: true,
            publisherConfirmationTrackingEnabled: true);

        await using var channel = await connection.CreateChannelAsync(
            channelOptions,
            cancellationToken);

        await channel.ExchangeDeclareAsync(
            exchange: _exchangeName,
            type: ExchangeType.Direct,
            durable: true,
            autoDelete: false,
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

        var properties = new BasicProperties
        {
            ContentType = "application/json",
            DeliveryMode = DeliveryModes.Persistent
        };

        foreach (var order in orders)
        {
            await channel.BasicPublishAsync(
                exchange: _exchangeName,
                routingKey: _routingKey,
                mandatory: true,
                basicProperties: properties,
                body: JsonSerializer.SerializeToUtf8Bytes(order),
                cancellationToken: cancellationToken);
        }
    }
}