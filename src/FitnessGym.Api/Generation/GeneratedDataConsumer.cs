using System.ComponentModel.DataAnnotations;
using System.Text.Json;
using FitnessGym.Contracts.Generation;
using FitnessGym.Contracts.Interfaces;
using FitnessGym.Domain.Exceptions;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using Microsoft.Extensions.Options;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;

namespace FitnessGym.Api.Generation;

/// <summary>
/// Получает пакеты последовательно. ACK отправляется только после фиксации транзакции.
/// </summary>
public sealed class GeneratedDataConsumer(
    IConfiguration configuration,
    IOptions<RabbitMqConsumerOptions> options,
    IServiceScopeFactory scopeFactory,
    ILogger<GeneratedDataConsumer> logger) : BackgroundService, IHealthCheck
{
    private volatile bool _ready;

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var factory = new ConnectionFactory
        {
            Uri = new Uri(configuration.GetConnectionString("rabbitmq")
                ?? throw new InvalidOperationException("Не задана строка подключения ConnectionStrings:rabbitmq.")),
            ClientProvidedName = "fitnessgym-api",
            AutomaticRecoveryEnabled = false,
            RequestedConnectionTimeout = TimeSpan.FromSeconds(5),
            RequestedHeartbeat = TimeSpan.FromSeconds(10),
        };
        var retrySeconds = options.Value.RetryDelaySeconds;
        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                await ConsumeAsync(factory, stoppingToken);
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                break;
            }
            catch (Exception exception)
            {
                logger.LogWarning("Получатель RabbitMQ переподключается после {ErrorType}. Повтор через {Seconds} с.",
                    exception.GetType().Name, retrySeconds);
            }
            finally
            {
                _ready = false;
            }
            await Task.Delay(TimeSpan.FromSeconds(retrySeconds), stoppingToken);
            retrySeconds = Math.Min(retrySeconds * 2, 30);
        }
    }

    private async Task ConsumeAsync(ConnectionFactory factory, CancellationToken stoppingToken)
    {
        await using var connection = await factory.CreateConnectionAsync(stoppingToken);
        await using var channel = await connection.CreateChannelAsync(cancellationToken: stoppingToken);
        var disconnected = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        channel.ChannelShutdownAsync += (_, reason) =>
        {
            disconnected.TrySetException(new IOException($"Канал RabbitMQ закрыт: {reason.ReplyCode}."));
            return Task.CompletedTask;
        };
        channel.CallbackExceptionAsync += (_, error) =>
        {
            disconnected.TrySetException(error.Exception);
            return Task.CompletedTask;
        };
        var queue = options.Value.QueueName;
        await channel.QueueDeclareAsync(queue + ".rejected", durable: true, exclusive: false,
            autoDelete: false, cancellationToken: stoppingToken);
        await channel.QueueDeclareAsync(queue, durable: true, exclusive: false, autoDelete: false,
            arguments: new Dictionary<string, object?>
            {
                ["x-dead-letter-exchange"] = "",
                ["x-dead-letter-routing-key"] = queue + ".rejected",
            }, cancellationToken: stoppingToken);
        await channel.BasicQosAsync(prefetchSize: 0, prefetchCount: 1, global: false, cancellationToken: stoppingToken);
        var consumer = new AsyncEventingBasicConsumer(channel);
        consumer.UnregisteredAsync += (_, _) =>
        {
            disconnected.TrySetException(new IOException("Подписка RabbitMQ отменена."));
            return Task.CompletedTask;
        };
        consumer.ReceivedAsync += async (_, delivery) =>
        {
            try
            {
                await ProcessAsync(channel, delivery, stoppingToken);
            }
            catch (Exception exception)
            {
                // Закрытие соединения возвращает неподтверждённое сообщение в очередь.
                disconnected.TrySetException(exception);
            }
        };
        await channel.BasicConsumeAsync(queue, autoAck: false, consumer: consumer, cancellationToken: stoppingToken);
        _ready = true;
        logger.LogInformation("Получатель готов; очередь {Queue}.", queue);
        await disconnected.Task.WaitAsync(stoppingToken);
    }

    private async Task ProcessAsync(IChannel channel, BasicDeliverEventArgs delivery, CancellationToken cancellationToken)
    {
        try
        {
            if (delivery.Body.Length > GenerationProtocol.MaxMessageBytes)
            {
                throw new ValidationException("Размер пакета превышает 1 МиБ.");
            }
            // Тело сообщения десериализуется до выхода из callback, пока память принадлежит клиенту RabbitMQ.
            var batch = JsonSerializer.Deserialize<GeneratedDataBatch>(delivery.Body.Span, GenerationProtocol.JsonOptions)
                        ?? throw new ValidationException("Получен пустой пакет.");
            await using var scope = scopeFactory.CreateAsyncScope();
            var imported = await scope.ServiceProvider.GetRequiredService<IGeneratedDataImporter>()
                .ImportAsync(batch, cancellationToken);
            await channel.BasicAckAsync(delivery.DeliveryTag, multiple: false, cancellationToken);
            logger.LogInformation("Пакет {MessageId}: {Result}.", batch.MessageId,
                imported ? "сохранён" : "уже обработан, повтор пропущен");
        }
        catch (Exception exception) when (exception is JsonException or ValidationException or EntityConflictException)
        {
            logger.LogWarning("Некорректный пакет отправлен в очередь отклонённых сообщений: {ErrorType}.",
                exception.GetType().Name);
            await channel.BasicRejectAsync(delivery.DeliveryTag, requeue: false, cancellationToken);
        }
    }

    public Task<HealthCheckResult> CheckHealthAsync(HealthCheckContext context, CancellationToken cancellationToken = default) =>
        Task.FromResult(_ready ? HealthCheckResult.Healthy() : HealthCheckResult.Unhealthy("Получатель RabbitMQ не подключён."));
}
