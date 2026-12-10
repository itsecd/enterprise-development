using System.Text;
using System.Text.Json;
using DryCleaning.Contracts.Dtos;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;

namespace DryCleaning.Api.Services;

/// <summary>
/// Фоновый сервис-консьюмер, читающий сообщения из очереди RabbitMQ
/// </summary>
public class OrderConsumerService(
    IConnection connection,
    IServiceScopeFactory scopeFactory,
    ILogger<OrderConsumerService> logger) : BackgroundService
{
    private const string QueueName = "orders-queue";

    /// <summary>
    /// Запускает фоновое прослушивание очереди заказов в RabbitMQ и передает сообщения в обработчик
    /// </summary>
    /// <param name="stoppingToken">Токен отмены для корректной остановки фоновой службы</param>
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        await using var channel = await connection.CreateChannelAsync(cancellationToken: stoppingToken);

        await channel.QueueDeclareAsync(
            queue: QueueName,
            durable: true,
            exclusive: false,
            autoDelete: false,
            arguments: null,
            cancellationToken: stoppingToken);

        var consumer = new AsyncEventingBasicConsumer(channel);

        consumer.ReceivedAsync += async (_, ea) =>
        {
            try
            {
                var body = ea.Body.ToArray();
                var json = Encoding.UTF8.GetString(body);
                var message = JsonSerializer.Deserialize<OrderMessageDto>(json);

                if (message is not null)
                {
                    using var scope = scopeFactory.CreateScope();
                    var handler = scope.ServiceProvider.GetRequiredService<IOrderMessageHandler>();
                    await handler.HandleAsync(message, stoppingToken);
                }

                await channel.BasicAckAsync(ea.DeliveryTag, multiple: false, cancellationToken: stoppingToken);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Ошибка при обработке сообщения из RabbitMQ");
                await channel.BasicNackAsync(ea.DeliveryTag, multiple: false, requeue: false, cancellationToken: stoppingToken);
            }
        };

        await channel.BasicConsumeAsync(
            queue: QueueName,
            autoAck: false,
            consumer: consumer,
            cancellationToken: stoppingToken);

        logger.LogInformation("Сервис приёма заказов из RabbitMQ запущен и слушает очередь {Queue}", QueueName);

        await Task.Delay(Timeout.Infinite, stoppingToken);
    }
}
