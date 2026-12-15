using AutoService.Contracts;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;

namespace AutoService.Messaging;

internal sealed class OrderConsumer(
    ConnectionFactory factory, OrderDeliveryHandler handler, ILogger<OrderConsumer> logger) : BackgroundService
{
    private volatile bool _isReady;

    public bool IsReady => _isReady;

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var failures = 0;
        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                await ConsumeAsync(stoppingToken);
                failures = 0;
                logger.LogWarning("Order queue subscription ended. Reconnecting to RabbitMQ.");
            }
            catch (Exception error) when (!stoppingToken.IsCancellationRequested)
            {
                failures = Math.Min(failures + 1, 4);
                logger.LogWarning(error, "RabbitMQ connection failed. Retrying the order subscription.");
            }

            await Task.Delay(TimeSpan.FromSeconds(1 << failures), stoppingToken);
        }
    }

    private async Task ConsumeAsync(CancellationToken stoppingToken)
    {
        await using var connection = await factory.CreateConnectionAsync("autoservice-order-consumer", stoppingToken);
        await using var channel = await connection.CreateChannelAsync(cancellationToken: stoppingToken);
        var disconnected = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);

        Task MarkDisconnectedAsync()
        {
            _isReady = false;
            disconnected.TrySetResult();

            return Task.CompletedTask;
        }

        connection.ConnectionShutdownAsync += (_, _) => MarkDisconnectedAsync();
        channel.ChannelShutdownAsync += (_, _) => MarkDisconnectedAsync();

        await channel.QueueDeclareAsync(OrderQueueNames.Rejected, durable: true, exclusive: false, autoDelete: false,
            cancellationToken: stoppingToken);
        await channel.QueueDeclareAsync(OrderQueueNames.Incoming, durable: true, exclusive: false, autoDelete: false,
            arguments: new Dictionary<string, object?>
            {
                ["x-dead-letter-exchange"] = "",
                ["x-dead-letter-routing-key"] = OrderQueueNames.Rejected
            }, cancellationToken: stoppingToken);
        await channel.BasicQosAsync(prefetchSize: 0, prefetchCount: 1, global: false, cancellationToken: stoppingToken);

        var consumer = new AsyncEventingBasicConsumer(channel);
        consumer.ReceivedAsync += (_, delivery) => handler.HandleAsync(channel, delivery, stoppingToken);
        consumer.UnregisteredAsync += (_, _) => MarkDisconnectedAsync();

        await channel.BasicConsumeAsync(OrderQueueNames.Incoming, autoAck: false, consumer, stoppingToken);
        _isReady = !disconnected.Task.IsCompleted;
        logger.LogInformation("Listening for generated orders on {Queue}.", OrderQueueNames.Incoming);
        try
        {
            await disconnected.Task.WaitAsync(stoppingToken);
        }
        finally
        {
            _isReady = false;
        }
    }
}
