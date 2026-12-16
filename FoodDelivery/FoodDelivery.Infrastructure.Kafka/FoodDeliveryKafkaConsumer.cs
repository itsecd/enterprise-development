using System.ComponentModel.DataAnnotations;
using Confluent.Kafka;
using FoodDelivery.Application.Contracts.Orders;
using FoodDelivery.Application.Exceptions;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace FoodDelivery.Infrastructure.Kafka;

/// <summary>
/// Читает контракты заказов из Kafka и передаёт их службе заказов
/// </summary>
/// <param name="configuration">Конфигурация Kafka</param>
/// <param name="consumer">Потребитель Kafka</param>
/// <param name="scopeFactory">Фабрика областей зависимостей</param>
/// <param name="logger">Логгер</param>
public sealed class FoodDeliveryKafkaConsumer(
    IConfiguration configuration,
    IConsumer<int, OrderRequest> consumer,
    IServiceScopeFactory scopeFactory,
    ILogger<FoodDeliveryKafkaConsumer> logger) : BackgroundService
{
    private readonly string _topicName = configuration["Kafka:TopicName"]
        ?? throw new InvalidOperationException("Не задан топик Kafka.");

    /// <inheritdoc/>
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        consumer.Subscribe(_topicName);
        logger.LogInformation("Чтение заказов из топика {Topic}", _topicName);

        try
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                ConsumeResult<int, OrderRequest> result;
                try
                {
                    result = consumer.Consume(stoppingToken);
                }
                catch (ConsumeException exception) when (!exception.Error.IsFatal)
                {
                    logger.LogWarning(exception, "Ошибка чтения топика {Topic}", _topicName);
                    continue;
                }

                var request = result.Message.Value;
                try
                {
                    Validator.ValidateObject(request, new ValidationContext(request), validateAllProperties: true);

                    await using var scope = scopeFactory.CreateAsyncScope();
                    var orderService = scope.ServiceProvider.GetRequiredService<IOrderService>();
                    await orderService.CreateAsync(request, stoppingToken);
                }
                catch (Exception exception) when (exception is ValidationException or InvalidReferenceException)
                {
                    logger.LogWarning(exception, "Пропущен некорректный заказ из топика {Topic}", result.Topic);
                }

                consumer.StoreOffset(result);
            }
        }
        catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
        {
            logger.LogInformation("Чтение топика {Topic} остановлено", _topicName);
        }
        finally
        {
            consumer.Close();
        }
    }
}
