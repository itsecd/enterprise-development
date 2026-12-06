using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace FoodDelivery.Generator;

/// <summary>
/// Фоновая служба, создаёт и отправляет партии заказов с заданным интервалом
/// </summary>
/// <param name="options">Настройки размера партии, лимита заказов и паузы между партиями</param>
/// <param name="generator">Генератор контрактов заказов</param>
/// <param name="publisher">Отправитель сгенерированных заказов</param>
/// <param name="logger">Журнал фоновой службы</param>
public sealed class OrderGeneratorService(
    IOptions<OrderGeneratorOptions> options,
    OrderGenerator generator,
    IOrderPublisher publisher,
    ILogger<OrderGeneratorService> logger) : BackgroundService
{
    /// <inheritdoc />
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var settings = options.Value;
        var remaining = settings.PayloadLimit;

        while (remaining > 0 && !stoppingToken.IsCancellationRequested)
        {
            var orders = generator.Generate(Math.Min(settings.BatchSize, remaining));

            await publisher.PublishAsync(orders, stoppingToken);

            remaining -= orders.Count;

            logger.LogInformation(
                "RabbitMQ подтвердил публикацию {Count} заказов, осталось {Remaining}",
                orders.Count,
                remaining);

            if (remaining > 0)
            {
                await Task.Delay(
                    TimeSpan.FromSeconds(settings.WaitTimeSeconds),
                    stoppingToken);
            }
        }
    }
}