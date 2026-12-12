using FoodDelivery.Contracts.Dtos;
using FoodDelivery.Generator.Options;
using Microsoft.Extensions.Options;
using NATS.Client.Core;

namespace FoodDelivery.Generator.Messaging;

/// <summary>
/// Отправляет контракты заказов в NATS
/// </summary>
public sealed class NatsOrderProducer(
    INatsConnection connection,
    IOptions<NatsOptions> options,
    ILogger<NatsOrderProducer> logger)
    : IOrderProducer
{
    private readonly NatsOptions _options = options.Value;

    /// <summary>
    /// Отправляет пачку заказов с повторными попытками при недоступности брокера
    /// </summary>
    public async Task SendAsync(
        IReadOnlyList<CreateOrderDto> orders,
        CancellationToken cancellationToken)
    {
        var payload = OrderBatchSerializer.Serialize(orders);

        var delay = TimeSpan.FromSeconds(
            _options.RetryDelay);

        var maxDelay = TimeSpan.FromSeconds(
            _options.MaxRetryDelay);

        for (var attempt = 1; ; attempt++)
        {
            cancellationToken.ThrowIfCancellationRequested();

            try
            {
                using var timeoutCts =
                    CancellationTokenSource
                        .CreateLinkedTokenSource(
                            cancellationToken);

                timeoutCts.CancelAfter(
                    TimeSpan.FromSeconds(_options.Timeout));

                var token = timeoutCts.Token;

                await connection.PingAsync(token);

                await connection.PublishAsync(
                    subject: _options.Subject,
                    data: payload,
                    cancellationToken: token);

                await connection.PingAsync(token);

                logger.LogInformation(
                    "Отправлена пачка из {Count} заказов " +
                    "в канал {Subject}",
                    orders.Count,
                    _options.Subject);

                return;
            }
            catch (Exception exception)
                when (!cancellationToken.IsCancellationRequested)
            {
                if (attempt >= _options.MaxAttempts)
                {
                    logger.LogError(
                        exception,
                        "Не удалось отправить заказы " +
                        "за {MaxAttempts} попыток",
                        _options.MaxAttempts);

                    throw;
                }

                logger.LogWarning(
                    exception,
                    "Ошибка подключения или отправки в NATS. " +
                    "Попытка {Attempt} из {MaxAttempts}. " +
                    "Повтор через {Delay} секунд",
                    attempt,
                    _options.MaxAttempts,
                    delay.TotalSeconds);

                await Task.Delay(delay, cancellationToken);

                delay = TimeSpan.FromSeconds(
                    Math.Min(
                        delay.TotalSeconds * 2,
                        maxDelay.TotalSeconds));
            }
        }
    }
}