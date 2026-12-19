using System.Text.Json;
using BeautySalon.Contracts.Dto;
using Confluent.Kafka;
using Microsoft.Extensions.Options;

namespace BeautySalon.Generator;

/// <summary>
/// Публикует сгенерированные записи в Kafka и повторяет временно неудачные попытки.
/// </summary>
public sealed class AppointmentProducer(
    IOptions<GeneratorOptions> options,
    IHostApplicationLifetime lifetime,
    ILogger<AppointmentProducer> logger) : BackgroundService
{
    /// <inheritdoc />
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var settings = options.Value;
        var factory = new AppointmentFactory(settings);
        var retryDelay = TimeSpan.FromSeconds(settings.RetryDelaySeconds);
        var interval = TimeSpan.FromSeconds(settings.IntervalSeconds);
        var config = new ProducerConfig
        {
            BootstrapServers = settings.BootstrapServers,
            Acks = Acks.All,
            EnableIdempotence = true,
            MessageSendMaxRetries = int.MaxValue,
            MessageTimeoutMs = settings.MessageTimeoutSeconds * 1000,
            ReconnectBackoffMs = 1_000,
            ReconnectBackoffMaxMs = 10_000,
            SocketKeepaliveEnable = true
        };

        using var producer = new ProducerBuilder<string, string>(config)
            .SetErrorHandler((_, error) =>
                logger.LogWarning("Ошибка Kafka у генератора: {Reason}", error.Reason))
            .Build();

        for (var index = 0; index < settings.Count && !stoppingToken.IsCancellationRequested; index++)
        {
            var appointment = factory.Next();
            await PublishWithRetriesAsync(producer, appointment, settings.Topic, retryDelay, stoppingToken);
            logger.LogInformation(
                "Отправлена запись {Number}/{Total}: клиент {ClientId}, мастер {MasterId}, услуга {ServiceId}, {DateTime}.",
                index + 1,
                settings.Count,
                appointment.ClientId,
                appointment.MasterId,
                appointment.ServiceId,
                appointment.DateTime);

            if (index + 1 < settings.Count)
            {
                await Task.Delay(interval, stoppingToken);
            }
        }

        producer.Flush(stoppingToken);
        if (!stoppingToken.IsCancellationRequested)
        {
            lifetime.StopApplication();
        }
    }

    private async Task PublishWithRetriesAsync(
        IProducer<string, string> producer,
        AppointmentEditDto appointment,
        string topic,
        TimeSpan retryDelay,
        CancellationToken stoppingToken)
    {
        var message = new Message<string, string>
        {
            Key = Guid.NewGuid().ToString("N"),
            Value = JsonSerializer.Serialize(appointment, JsonSerializerOptions.Web)
        };

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                await producer.ProduceAsync(topic, message, stoppingToken);
                return;
            }
            catch (ProduceException<string, string> error) when (CanRetry(error.Error))
            {
                logger.LogWarning(
                    error,
                    "Kafka временно недоступна. Повторная отправка записи через {Delay} с.",
                    retryDelay.TotalSeconds);
            }
            catch (KafkaException error) when (CanRetry(error.Error))
            {
                logger.LogWarning(
                    error,
                    "Ошибка публикации в Kafka. Повтор через {Delay} с.",
                    retryDelay.TotalSeconds);
            }

            await Task.Delay(retryDelay, stoppingToken);
        }
    }

    private static bool CanRetry(Confluent.Kafka.Error error) =>
        error.Code is ErrorCode.Local_MsgTimedOut
            or ErrorCode.Local_Transport
            or ErrorCode.Local_AllBrokersDown
            or ErrorCode.Local_TimedOut
            or ErrorCode.Local_QueueFull
            or ErrorCode.Local_WaitCoord
            or ErrorCode.Local_Retry
            or ErrorCode.UnknownTopicOrPart
            or ErrorCode.LeaderNotAvailable
            or ErrorCode.NotLeaderForPartition
            or ErrorCode.RequestTimedOut
            or ErrorCode.BrokerNotAvailable
            or ErrorCode.NetworkException
            or ErrorCode.NotEnoughReplicas
            or ErrorCode.NotEnoughReplicasAfterAppend;
}
