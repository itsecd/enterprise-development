using System.ComponentModel.DataAnnotations;
using System.Text.Json;
using FoodDelivery.Contracts.Dtos;
using FoodDelivery.Contracts.Interfaces;
using FoodDelivery.Contracts.Messaging;
using NATS.Client.Core;

namespace FoodDelivery.Api.Messaging;

/// <summary>
/// Фоновая служба получения заказов из NATS
/// </summary>
public sealed class OrderNatsConsumer(
    INatsConnection connection,
    IConfiguration configuration,
    IServiceScopeFactory scopeFactory,
    NatsConsumerState state,
    ILogger<OrderNatsConsumer> logger)
    : BackgroundService
{
    private readonly string _subject =
        configuration["Nats:Subject"]
        ?? NatsSubjects.CreateOrders;

    private static readonly TimeSpan _initialRetryDelay =
        TimeSpan.FromSeconds(2);

    private static readonly TimeSpan _maxRetryDelay =
        TimeSpan.FromSeconds(30);

    /// <summary>
    /// Подключается к NATS и получает сообщения
    /// </summary>
    protected override async Task ExecuteAsync(
        CancellationToken stoppingToken)
    {
        var delay = _initialRetryDelay;

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                state.IsReady = false;

                using var timeoutCts =
                    CancellationTokenSource
                        .CreateLinkedTokenSource(
                            stoppingToken);

                timeoutCts.CancelAfter(
                    TimeSpan.FromSeconds(5));

                await connection.PingAsync(
                    timeoutCts.Token);

                await using var subscription =
                    await connection.SubscribeCoreAsync<string>(
                        subject: _subject,
                        queueGroup: "fooddelivery-api",
                        cancellationToken: stoppingToken);

                await connection.PingAsync(
                    timeoutCts.Token);

                state.IsReady = true;

                delay = _initialRetryDelay;

                logger.LogInformation(
                    "Потребитель подписан на канал {Subject}",
                    _subject);

                await foreach (
                    var message in subscription.Msgs
                        .ReadAllAsync(stoppingToken))
                {
                    if (message.Error is not null)
                    {
                        logger.LogWarning(
                            message.Error,
                            "Ошибка чтения сообщения NATS");

                        continue;
                    }

                    if (string.IsNullOrWhiteSpace(
                        message.Data))
                    {
                        logger.LogWarning(
                            "Получено пустое сообщение");

                        continue;
                    }

                    await ProcessMessageAsync(
                        message.Data,
                        stoppingToken);
                }
            }
            catch (OperationCanceledException)
                when (stoppingToken.IsCancellationRequested)
            {
                break;
            }
            catch (Exception exception)
            {
                state.IsReady = false;

                logger.LogWarning(
                    exception,
                    "Ошибка подключения или чтения NATS. " +
                    "Повтор через {Delay} секунд",
                    delay.TotalSeconds);
            }
            finally
            {
                state.IsReady = false;
            }

            try
            {
                await Task.Delay(delay, stoppingToken);
            }
            catch (OperationCanceledException)
                when (stoppingToken.IsCancellationRequested)
            {
                break;
            }

            delay = TimeSpan.FromSeconds(
                Math.Min(
                    delay.TotalSeconds * 2,
                    _maxRetryDelay.TotalSeconds));
        }

        logger.LogInformation(
            "Потребитель заказов остановлен");
    }

    /// <summary>
    /// Десериализует входящее сообщение
    /// </summary>
    private async Task ProcessMessageAsync(
        string payload,
        CancellationToken cancellationToken)
    {
        List<CreateOrderDto> orders;

        try
        {
            orders = OrderBatchDeserializer
                .Deserialize(payload);
        }
        catch (JsonException exception)
        {
            logger.LogWarning(
                exception,
                "Получен некорректный JSON");

            return;
        }

        logger.LogInformation(
            "Получена пачка из {Count} заказов",
            orders.Count);

        await SaveBatchAsync(
            orders,
            cancellationToken);
    }

    /// <summary>
    /// Сохраняет полученные заказы в базе данных
    /// </summary>
    private async Task SaveBatchAsync(
        IReadOnlyList<CreateOrderDto> orders,
        CancellationToken cancellationToken)
    {
        var saved = 0;
        var skipped = 0;

        foreach (var order in orders)
        {
            cancellationToken.ThrowIfCancellationRequested();

            try
            {
                if (order is null)
                {
                    throw new ValidationException(
                        "Контракт заказа отсутствует");
                }

                ValidateOrder(order);

                await using var scope =
                    scopeFactory.CreateAsyncScope();

                var orderService = scope.ServiceProvider
                    .GetRequiredService<IOrderService>();

                var createdOrder =
                    await orderService.CreateAsync(order);

                saved++;

                logger.LogInformation(
                    "Заказ {OrderId} сохранён в базе данных",
                    createdOrder.Id);
            }
            catch (Exception exception)
                when (exception is ValidationException
                    or ArgumentException)
            {
                skipped++;

                logger.LogWarning(
                    exception,
                    "Заказ не прошёл валидацию");
            }
            catch (Exception exception)
                when (exception is not OperationCanceledException)
            {
                skipped++;

                logger.LogError(
                    exception,
                    "Ошибка сохранения заказа в базе данных");
            }
        }

        logger.LogInformation(
            "Пачка обработана. " +
            "Сохранено: {Saved}. " +
            "Пропущено: {Skipped}",
            saved,
            skipped);
    }

    /// <summary>
    /// Проверяет корректность контракта заказа
    /// </summary>
    private static void ValidateOrder(
        CreateOrderDto order)
    {
        Validator.ValidateObject(
            order,
            new ValidationContext(order),
            validateAllProperties: true);

        if (order.DeliveryTime <= order.OrderTime)
        {
            throw new ValidationException(
                "Время доставки должно быть позже " +
                "времени оформления заказа");
        }

        if (order.TotalAmount <= 0 ||
            order.TotalAmount > 10000000m)
        {
            throw new ValidationException(
                "Некорректная сумма заказа");
        }
    }
}