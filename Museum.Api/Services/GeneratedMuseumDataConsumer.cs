using System.Text.Json;
using System.Text.Json.Serialization;
using Museum.Contracts;
using Museum.Infrastructure.Services;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;

namespace Museum.Api.Services;

/// <summary>
/// Получает сгенерированные контракты из RabbitMQ и передаёт их на сохранение.
/// </summary>
/// <param name="logger">Журнал событий.</param>
/// <param name="configuration">Конфигурация приложения.</param>
/// <param name="scopeFactory">Фабрика областей зависимостей.</param>
public class GeneratedMuseumDataConsumer(
    ILogger<GeneratedMuseumDataConsumer> logger,
    IConfiguration configuration,
    IServiceScopeFactory scopeFactory) : BackgroundService
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web)
    {
        Converters = { new JsonStringEnumConverter() }
    };
    private static readonly TimeSpan RetryDelay = TimeSpan.FromSeconds(5);

    /// <inheritdoc />
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var connectionString = configuration.GetConnectionString(MuseumMessaging.ConnectionName);
        if (string.IsNullOrWhiteSpace(connectionString))
        {
            logger.LogWarning("RabbitMQ is not configured. Message consumer is disabled.");
            return;
        }

        var factory = new ConnectionFactory
        {
            Uri = new Uri(connectionString),
            AutomaticRecoveryEnabled = false,
            ConsumerDispatchConcurrency = 1
        };

        try
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    await using var connection = await factory.CreateConnectionAsync(
                        cancellationToken: stoppingToken);
                    await using var channel = await connection.CreateChannelAsync(
                        cancellationToken: stoppingToken);

                    await channel.QueueDeclareAsync(
                        queue: MuseumMessaging.QueueName,
                        durable: true,
                        exclusive: false,
                        autoDelete: false,
                        arguments: null,
                        cancellationToken: stoppingToken);
                    await channel.BasicQosAsync(0, 1, false, stoppingToken);

                    var consumer = new AsyncEventingBasicConsumer(channel);
                    var disconnected = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
                    consumer.ShutdownAsync += (_, _) =>
                    {
                        disconnected.TrySetResult();
                        return Task.CompletedTask;
                    };
                    consumer.UnregisteredAsync += (_, _) =>
                    {
                        disconnected.TrySetResult();
                        return Task.CompletedTask;
                    };
                    consumer.ReceivedAsync += async (_, delivery) =>
                    {
                        try
                        {
                            await ProcessAsync(channel, delivery, stoppingToken);
                        }
                        catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
                        {
                            // При остановке неподтверждённое сообщение вернётся в очередь.
                        }
                        catch (Exception exception)
                        {
                            logger.LogWarning(exception, "RabbitMQ message acknowledgement failed.");
                            disconnected.TrySetResult();
                        }
                    };

                    await channel.BasicConsumeAsync(
                        queue: MuseumMessaging.QueueName,
                        autoAck: false,
                        consumer: consumer,
                        cancellationToken: stoppingToken);
                    logger.LogInformation("Consumer connected to queue {Queue}.", MuseumMessaging.QueueName);

                    // Проверяем состояние соединения и учитываем отмену подписки брокером.
                    while (connection.IsOpen && channel.IsOpen && !disconnected.Task.IsCompleted)
                    {
                        stoppingToken.ThrowIfCancellationRequested();
                        await Task.WhenAny(disconnected.Task, Task.Delay(1000, stoppingToken));
                    }
                }
                catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
                {
                    break;
                }
                catch (Exception exception) when (!stoppingToken.IsCancellationRequested)
                {
                    logger.LogWarning(exception, "RabbitMQ connection or consumer operation failed.");
                }

                if (!stoppingToken.IsCancellationRequested)
                {
                    logger.LogInformation("Retrying RabbitMQ connection in {Seconds} seconds.", RetryDelay.TotalSeconds);
                    await Task.Delay(RetryDelay, stoppingToken);
                }
            }
        }
        catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
        {
            // Штатная остановка приложения.
        }
    }

    private async Task ProcessAsync(IChannel channel, BasicDeliverEventArgs delivery, CancellationToken cancellationToken)
    {
        var messageId = delivery.BasicProperties.MessageId;
        try
        {
            var data = JsonSerializer.Deserialize<GeneratedMuseumData>(delivery.Body.Span, JsonOptions)
                ?? throw new InvalidDataException("Empty museum data contract.");

            await using var scope = scopeFactory.CreateAsyncScope();
            var service = scope.ServiceProvider.GetRequiredService<GeneratedMuseumDataService>();
            await service.SaveAsync(data, cancellationToken);
        }
        catch (Exception exception) when (exception is JsonException or InvalidDataException)
        {
            logger.LogWarning(exception, "Invalid message {MessageId} rejected.", messageId);
            await channel.BasicRejectAsync(delivery.DeliveryTag, requeue: false, cancellationToken: cancellationToken);
            return;
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            throw;
        }
        catch (Exception exception)
        {
            logger.LogError(exception, "Failed to save message {MessageId}. Retrying processing.", messageId);
            await Task.Delay(RetryDelay, cancellationToken);
            await channel.BasicNackAsync(delivery.DeliveryTag, multiple: false, requeue: true, cancellationToken: cancellationToken);
            return;
        }

        await channel.BasicAckAsync(delivery.DeliveryTag, multiple: false, cancellationToken: cancellationToken);
        logger.LogInformation("Museum data from message {MessageId} saved to SQL Server.", messageId);
    }
}
