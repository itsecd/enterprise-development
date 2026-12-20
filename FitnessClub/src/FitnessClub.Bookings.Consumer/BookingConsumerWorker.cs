using System.Text.Json;
using Confluent.Kafka;
using FitnessClub.Infrastructure.Kafka;
using FitnessClub.Infrastructure.Kafka.Configuration;
using Microsoft.Extensions.Options;
using Polly;

namespace FitnessClub.Bookings.Consumer;

internal sealed class BookingConsumerWorker(
    IConsumer<string, string> consumer,
    BookingMessageHandler handler,
    KafkaFailurePublisher failures,
    IOptions<KafkaOptions> options,
    ILogger<BookingConsumerWorker> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        consumer.Subscribe(options.Value.BookingTopic);
        try
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                ConsumeResult<string, string> record;
                try
                {
                    record = consumer.Consume(stoppingToken);
                }
                catch (ConsumeException exception) when (KafkaErrorClassifier.IsTransient(exception.Error))
                {
                    logger.LogWarning("Чтение приостановлено ({Code}). Ожидаем Kafka", exception.Error.Code);
                    continue;
                }
                await ProcessAsync(record, stoppingToken);
                StoreOffset(record);
            }
        }
        finally
        {
            consumer.Close();
        }
    }

    private async Task ProcessAsync(ConsumeResult<string, string> record, CancellationToken token)
    {
        try
        {
            await handler.HandleAsync(record.Message.Value, token);
        }
        catch (Exception exception) when (!token.IsCancellationRequested &&
            exception is JsonException or HttpRequestException or OperationCanceledException or ExecutionRejectedException)
        {
            await failures.SendToDeadLetterAsync(record, exception, token);
        }
    }

    private void StoreOffset(ConsumeResult<string, string> record)
    {
        try
        {
            consumer.StoreOffset(record);
        }
        catch (KafkaException exception) when (exception.Error.Code is ErrorCode.Local_State or ErrorCode.Local_AssignmentLost)
        {
            logger.LogWarning("Потеряно назначение {Partition}. Возможна повторная доставка", record.TopicPartition);
        }
    }
}
