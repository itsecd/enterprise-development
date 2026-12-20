using System.ComponentModel.DataAnnotations;
using System.Net;
using System.Text.Json;
using Confluent.Kafka;
using FitnessClub.Infrastructure.Kafka;
using FitnessClub.Infrastructure.Kafka.Configuration;
using Microsoft.Extensions.Options;
using Polly;
using Polly.Retry;

namespace FitnessClub.EntityEvents.Consumer;

internal sealed class BookingConsumerWorker(
    IConsumer<string, string> consumer,
    BookingMessageHandler handler,
    KafkaFailurePublisher failures,
    IOptions<KafkaOptions> options,
    ILogger<BookingConsumerWorker> logger) : BackgroundService
{
    private readonly KafkaOptions _settings = options.Value;

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var retry = CreateRetryPipeline();
        try
        {
            consumer.Subscribe(_settings.BookingTopic);
            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    var record = consumer.Consume(stoppingToken);
                    await ProcessAsync(record, retry, stoppingToken);
                    stoppingToken.ThrowIfCancellationRequested();
                    consumer.Commit(record);
                }
                catch (KafkaException exception) when (CanResume(exception))
                {
                    // После сбоя DLT или Commit чтение следующей записи могло бы пропустить текущий offset.
                    logger.LogWarning(exception, "Возобновляем чтение с подтверждённых смещений группы {Group}",
                        _settings.ConsumerGroupId);
                    consumer.Unsubscribe();
                    await Task.Delay(TimeSpan.FromSeconds(_settings.RetryDelaySeconds), stoppingToken);
                    consumer.Subscribe(_settings.BookingTopic);
                }
            }
        }
        catch (KafkaException exception)
        {
            logger.LogCritical(exception, "Ошибка Kafka. Потребитель остановлен без подтверждения текущей записи");
            Environment.ExitCode = 1;
            throw;
        }
        finally
        {
            consumer.Close();
        }
    }

    private async Task ProcessAsync(ConsumeResult<string, string> record, ResiliencePipeline retry,
        CancellationToken token)
    {
        var attempts = 0;
        try
        {
            await retry.ExecuteAsync(ct =>
            {
                attempts++;
                return handler.HandleAsync(record.Message, ct);
            }, token);
        }
        catch (Exception exception) when (!token.IsCancellationRequested &&
            exception is JsonException or InvalidDataException or ValidationException
                or HttpRequestException or OperationCanceledException or ExecutionRejectedException)
        {
            await failures.SendToDeadLetterAsync(record, attempts - 1, exception, token);
        }
    }

    private ResiliencePipeline CreateRetryPipeline()
    {
        if (_settings.MaxProcessingRetries == 0)
            return ResiliencePipeline.Empty;

        return new ResiliencePipelineBuilder()
            .AddRetry(new RetryStrategyOptions
            {
                MaxRetryAttempts = _settings.MaxProcessingRetries,
                Delay = TimeSpan.FromSeconds(_settings.RetryDelaySeconds),
                OnRetry = args =>
                {
                    logger.LogWarning(args.Outcome.Exception, "Повтор обработки заявки {Attempt} из {MaxRetries}",
                        args.AttemptNumber + 1, _settings.MaxProcessingRetries);
                    return ValueTask.CompletedTask;
                },
                ShouldHandle = args => ValueTask.FromResult(!args.Context.CancellationToken.IsCancellationRequested &&
                    args.Outcome.Exception is OperationCanceledException or ExecutionRejectedException or HttpRequestException
                    {
                        StatusCode: null or HttpStatusCode.RequestTimeout or HttpStatusCode.TooManyRequests
                            or >= HttpStatusCode.InternalServerError
                    })
            }).Build();
    }

    private static bool CanResume(KafkaException exception) =>
        !exception.Error.IsFatal && (KafkaErrorClassifier.IsTransient(exception.Error) ||
            exception.Error.Code is ErrorCode.Local_State or ErrorCode.Local_AssignmentLost or
            ErrorCode.RebalanceInProgress or ErrorCode.IllegalGeneration or ErrorCode.UnknownMemberId or
            ErrorCode.Local_MaxPollExceeded);
}
