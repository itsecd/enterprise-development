using Confluent.Kafka;
using FoodDelivery.Application.Contracts.Orders;
using Microsoft.Extensions.Options;

namespace FoodDelivery.Generator.Kafka;

/// <summary>
/// Генерирует заказы партиями и отправляет их в Kafka
/// </summary>
/// <param name="configuration">Конфигурация Kafka</param>
/// <param name="options">Параметры генерации заказов</param>
/// <param name="producer">Продюсер Kafka</param>
/// <param name="logger">Логгер</param>
internal sealed class OrderGeneratorService(
    IConfiguration configuration,
    IOptions<GeneratorOptions> options,
    IProducer<int, OrderRequest> producer,
    ILogger<OrderGeneratorService> logger) : BackgroundService
{
    private readonly string _topicName = configuration["Kafka:TopicName"]
        ?? throw new InvalidOperationException("Не задан топик Kafka.");

    /// <inheritdoc/>
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var settings = options.Value;
        var sent = 0;
        while (sent < settings.PayloadLimit)
        {
            var batch = OrderGenerator.GenerateOrders(Math.Min(settings.BatchSize, settings.PayloadLimit - sent));
            foreach (var order in batch)
            {
                await SendOrderAsync(order, stoppingToken);
            }

            sent += batch.Count;
            logger.LogInformation("Отправлено заказов в Kafka: {Count} из {Total}", sent, settings.PayloadLimit);

            if (sent < settings.PayloadLimit)
            {
                await Task.Delay(TimeSpan.FromSeconds(settings.WaitTime), stoppingToken);
            }
        }
    }

    /// <summary>
    /// Отправляет заказ и повторяет попытку, если истёк срок отправки и сообщение точно не записано
    /// </summary>
    /// <param name="order">Контракт заказа</param>
    /// <param name="cancellationToken">Токен отмены отправки</param>
    private async Task SendOrderAsync(OrderRequest order, CancellationToken cancellationToken)
    {
        var message = new Message<int, OrderRequest>
        {
            Key = order.RestaurantId,
            Value = order
        };

        while (true)
        {
            cancellationToken.ThrowIfCancellationRequested();
            try
            {
                await producer.ProduceAsync(_topicName, message, cancellationToken);
                return;
            }
            catch (ProduceException<int, OrderRequest> exception) when (
                exception.Error.Code == ErrorCode.Local_MsgTimedOut &&
                exception.DeliveryResult.Status == PersistenceStatus.NotPersisted)
            {
                logger.LogWarning("Истёк срок отправки заказа в топик {Topic}. Повтор через одну секунду", _topicName);
                await Task.Delay(TimeSpan.FromSeconds(1), cancellationToken);
            }
        }
    }
}
