using System.Globalization;
using System.Text;
using System.Text.Json;
using Confluent.Kafka;
using FitnessClub.Contracts.Interfaces;
using FitnessClub.Contracts.Messaging;
using FitnessClub.Infrastructure.Kafka.Configuration;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace FitnessClub.Infrastructure.Kafka;

internal sealed class KafkaConsumerWorker<TDto>(
    KafkaConnectionOptions connection,
    KafkaStreamOptions stream,
    ILogger<KafkaConsumerWorker<TDto>> logger,
    IEntityEventHandler<TDto> eventHandler,
    KafkaFailurePublisher failurePublisher) : BackgroundService
{
    private static readonly JsonSerializerOptions _jsonOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        using var consumer = new ConsumerBuilder<string, string>(
            KafkaClientConfigFactory.CreateConsumer(connection, stream.Consumer)).Build();
        consumer.Subscribe([stream.Main.Name, stream.Retry.Name]);
        if (logger.IsEnabled(LogLevel.Information))
            logger.LogInformation("Consumer группы {GroupId} подписан на {Topic} и {RetryTopic}",
                stream.Consumer.GroupId, stream.Main.Name, stream.Retry.Name);
        try
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                ConsumeResult<string, string> result;
                try
                {
                    result = consumer.Consume(stoppingToken);
                }
                catch (ConsumeException exception)
                    when (KafkaErrorClassifier.IsTemporaryConnectionError(exception.Error))
                {
                    logger.LogWarning(exception, "Kafka временно недоступна");
                    await Task.Delay(TimeSpan.FromSeconds(3), stoppingToken);
                    continue;
                }
                await ProcessAsync(result, stoppingToken);
                stoppingToken.ThrowIfCancellationRequested();
                consumer.Commit(result);
            }
        }
        catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
        {
            if (logger.IsEnabled(LogLevel.Information))
                logger.LogInformation("Остановка Kafka consumer для топика {Topic}", stream.Main.Name);
        }
        finally
        {
            consumer.Close();
        }
    }

    private async Task ProcessAsync(ConsumeResult<string, string> result, CancellationToken cancellationToken)
    {
        var retryCount = 0;

        EntityChangedEvent<TDto> entityEvent;

        try
        {
            retryCount = GetRetryCount(result);
            entityEvent = Deserialize(result.Message.Value);
            if (retryCount > stream.Consumer.MaxRetries)
            {
                throw new InvalidDataException(
                    "Превышено количество повторных попыток.");
            }
            await eventHandler.HandleAsync(entityEvent, cancellationToken);
        }
        catch (Exception exception)
            when (!cancellationToken.IsCancellationRequested &&
                exception is JsonException or InvalidDataException)
        {
            await failurePublisher.SendToDeadLetterAsync(
                stream.DeadLetter.Name, result, retryCount, exception, cancellationToken);
        }
        catch (Exception exception)
            when (!cancellationToken.IsCancellationRequested)
        {
            if (retryCount < stream.Consumer.MaxRetries)
            {
                await failurePublisher.SendToRetryAsync(
                    stream.Retry.Name, result, retryCount + 1, cancellationToken);
            }
            else
            {
                await failurePublisher.SendToDeadLetterAsync(
                    stream.DeadLetter.Name, result, retryCount, exception, cancellationToken);
            }
        }
    }

    private static EntityChangedEvent<TDto> Deserialize(string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new JsonException("Получено пустое сообщение.");
        var entityEvent = JsonSerializer.Deserialize<EntityChangedEvent<TDto>>(value, _jsonOptions)
            ?? throw new JsonException("Не удалось десериализовать событие.");
        if (string.IsNullOrWhiteSpace(entityEvent.EventType) ||
            entityEvent.EntityId <= 0 ||
            entityEvent.OccurredAt == default)
            throw new InvalidDataException("Некорректный контракт события.");
        if (entityEvent.Payload is IHasId entity &&
            entity.Id != entityEvent.EntityId)
            throw new InvalidDataException("Идентификаторы события и Payload не совпадают.");
        return entityEvent;
    }

    private int GetRetryCount(ConsumeResult<string, string> result)
    {
        if (result.Topic == stream.Main.Name)
        {
            return 0;
        }
        var headers = result.Message.Headers;
        if (headers is null ||
            !headers.TryGetLastBytes(KafkaFailurePublisher.RetryCountHeader, out var bytes) ||
            bytes is null ||
            !int.TryParse(Encoding.UTF8.GetString(bytes), NumberStyles.None,
                CultureInfo.InvariantCulture, out var retryCount) ||
            retryCount <= 0)
            throw new InvalidDataException("Некорректный заголовок retry-count.");
        return retryCount;
    }
}
