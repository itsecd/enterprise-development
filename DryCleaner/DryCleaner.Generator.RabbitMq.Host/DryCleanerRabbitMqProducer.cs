using DryCleaner.Application.Contracts.Order;
using DryCleaner.Generator.RabbitMq.Host.Options;
using DryCleaner.Generator.Services;
using Microsoft.Extensions.Options;
using RabbitMQ.Client;
using System.Text.Json;

namespace DryCleaner.Generator.RabbitMq.Host;

/// <summary>
/// Отправляет пакеты заказов в очередь RabbitMQ.
/// </summary>
/// <param name="connection">Подключение к брокеру сообщений.</param>
/// <param name="options">Настройки отправки заказов.</param>
/// <param name="logger">Логгер для записи событий отправителя.</param>
public class DryCleanerRabbitMqProducer(
    IConnection connection,
    IOptions<RabbitMqOptions> options,
    ILogger<DryCleanerRabbitMqProducer> logger) : IProducerService
{
    /// <summary>
    /// Отправляет пакет заказов и ожидает подтверждение брокера.
    /// </summary>
    /// <param name="batch">Пакет заказов.</param>
    /// <param name="cancellationToken">Токен отмены операции.</param>
    /// <returns>Задача отправки пакета заказов.</returns>
    public async Task SendAsync(IList<OrderCreateUpdateDto> batch, CancellationToken cancellationToken)
    {
        var queueName = options.Value.QueueName;

        try
        {
            logger.LogInformation("Sending a batch of {count} orders to {queue}.", batch.Count, queueName);

            var channelOptions = new CreateChannelOptions(
                publisherConfirmationsEnabled: true,
                publisherConfirmationTrackingEnabled: true);

            await using var channel = await connection.CreateChannelAsync(channelOptions, cancellationToken);

            await channel.QueueDeclareAsync(
                queue: queueName,
                durable: true,
                exclusive: false,
                autoDelete: false,
                cancellationToken: cancellationToken);

            var payload = JsonSerializer.SerializeToUtf8Bytes(batch);
            var properties = new BasicProperties
            {
                ContentType = "application/json",
                Persistent = true
            };

            await channel.BasicPublishAsync(
                exchange: string.Empty,
                routingKey: queueName,
                mandatory: true,
                basicProperties: properties,
                body: payload,
                cancellationToken: cancellationToken);

            logger.LogInformation("A batch of {count} orders was sent to {queue}.", batch.Count, queueName);
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            throw;
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "An error occurred while sending a batch of {count} orders to {queue}.",
                batch.Count, queueName);
            throw;
        }
    }
}
