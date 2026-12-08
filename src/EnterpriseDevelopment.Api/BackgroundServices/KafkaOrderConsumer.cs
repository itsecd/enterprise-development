using System.Text.Json;
using Confluent.Kafka;
using EnterpriseDevelopment.Api.Options;
using EnterpriseDevelopment.Application.Exceptions;
using EnterpriseDevelopment.Application.Interfaces;
using EnterpriseDevelopment.Contracts.DTOs.Orders;
using Microsoft.Extensions.Options;
using Npgsql;

namespace EnterpriseDevelopment.Api.BackgroundServices;

/// <summary>
/// Получает сгенерированные заказы из Kafka и сохраняет их через сервис заказов
/// </summary>
/// <param name="consumer">Клиент Kafka, управляемый контейнером зависимостей</param>
/// <param name="scopeFactory">Фабрика областей для обработки заказов</param>
/// <param name="options">Настройки фоновой службы</param>
/// <param name="logger">Журнал обработки заказов</param>
public class KafkaOrderConsumer(
    IConsumer<Ignore, string> consumer,
    IServiceScopeFactory scopeFactory,
    IOptions<KafkaConsumerOptions> options,
    ILogger<KafkaOrderConsumer> logger) : BackgroundService
{
    private static readonly JsonSerializerOptions OrderJsonOptions = new()
    {
        RespectRequiredConstructorParameters = true
    };

    /// <inheritdoc />
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var settings = options.Value;

        try
        {
            consumer.Subscribe(settings.Topic);
            while (!stoppingToken.IsCancellationRequested)
            {
                var result = await RetryAsync(
                    () => Task.FromResult(consumer.Consume(stoppingToken)),
                    IsTransientKafkaReadError, "чтение из Kafka", stoppingToken);

                if (result.IsPartitionEOF)
                {
                    continue;
                }

                logger.LogInformation("Получено сообщение Kafka {Position}", result.TopicPartitionOffset);

                await RetryAsync(() => SaveOrderAsync(result, stoppingToken),
                    IsTransientDatabaseError, "сохранение заказа", stoppingToken);

                // Пока текущий offset не подтверждён, следующее сообщение не читаем.
                await RetryAsync(() =>
                {
                    consumer.Commit(result);
                    return Task.CompletedTask;
                }, IsTransientKafkaError, "подтверждение offset Kafka", stoppingToken);
            }
        }
        catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
        {
            // Штатная остановка фоновой службы.
        }
        catch (Exception exception)
        {
            logger.LogError(exception, "Обработка заказов из Kafka остановлена, топик {Topic}", settings.Topic);
            throw;
        }
        finally
        {
            try
            {
                consumer.Close();
            }
            catch (KafkaException exception)
            {
                logger.LogWarning(exception, "Не удалось штатно закрыть consumer Kafka");
            }
        }
    }

    private async Task SaveOrderAsync(ConsumeResult<Ignore, string> result, CancellationToken cancellationToken)
    {
        CreateOrderDto order;
        try
        {
            var json = result.Message?.Value ?? throw new JsonException("Сообщение не содержит JSON");
            order = JsonSerializer.Deserialize<CreateOrderDto>(json, OrderJsonOptions)
                ?? throw new JsonException("Сообщение не содержит заказ");
        }
        catch (JsonException exception)
        {
            logger.LogWarning(exception, "Пропущено сообщение с некорректным JSON, позиция {Position}",
                result.TopicPartitionOffset);
            return;
        }

        await using var scope = scopeFactory.CreateAsyncScope();
        var orderService = scope.ServiceProvider.GetRequiredService<IOrderService>();
        try
        {
            var savedOrder = await orderService.CreateAsync(order with
            {
                CreatedAt = order.CreatedAt.ToUniversalTime(),
                DeliveredAt = order.DeliveredAt.ToUniversalTime()
            }, cancellationToken);

            logger.LogInformation("Сохранён заказ {OrderId} из Kafka, позиция {Position}",
                savedOrder.Id, result.TopicPartitionOffset);
        }
        catch (Exception exception) when (exception is
            ArgumentException or KeyNotFoundException or OrderDishRestaurantMismatchException)
        {
            logger.LogWarning(exception, "Пропущен некорректный заказ из Kafka, позиция {Position}",
                result.TopicPartitionOffset);
        }
    }

    private async Task RetryAsync(
        Func<Task> operation, Func<Exception, bool> isTransient, string description, CancellationToken cancellationToken)
    {
        await RetryAsync(async () =>
        {
            await operation();
            return true;
        }, isTransient, description, cancellationToken);
    }

    private async Task<T> RetryAsync<T>(
        Func<Task<T>> operation, Func<Exception, bool> isTransient, string description,
        CancellationToken cancellationToken)
    {
        var settings = options.Value;
        for (var retries = 0; ; retries++)
        {
            cancellationToken.ThrowIfCancellationRequested();
            try
            {
                return await operation();
            }
            catch (Exception exception) when (retries < settings.MaxRetries && isTransient(exception))
            {
                logger.LogWarning(exception, "Временная ошибка, операция {Operation}, повтор {Retry} из {MaxRetries}",
                    description, retries + 1, settings.MaxRetries);
                await Task.Delay(settings.RetryDelayMilliseconds, cancellationToken);
            }
        }
    }

    private static bool IsTransientKafkaReadError(Exception exception)
    {
        return IsTransientKafkaError(exception) ||
            exception is ConsumeException { Error.IsFatal: false, Error.Code:
                ErrorCode.UnknownTopicOrPart or ErrorCode.Local_UnknownTopic or ErrorCode.LeaderNotAvailable };
    }

    private static bool IsTransientKafkaError(Exception exception)
    {
        return exception is KafkaException { Error.IsFatal: false } kafkaException &&
            kafkaException.Error.Code is
                ErrorCode.Local_Transport or ErrorCode.Local_AllBrokersDown or ErrorCode.Local_TimedOut or
                ErrorCode.Local_WaitCoord or ErrorCode.RequestTimedOut or ErrorCode.NetworkException or
                ErrorCode.GroupCoordinatorNotAvailable or ErrorCode.NotCoordinatorForGroup;
    }

    private static bool IsTransientDatabaseError(Exception exception)
    {
        for (Exception? cause = exception; cause is not null; cause = cause.InnerException)
        {
            if (cause is NpgsqlException { IsTransient: true } or TimeoutException)
            {
                return true;
            }
        }

        return false;
    }
}
