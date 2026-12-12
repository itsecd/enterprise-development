using System.Text.Json;
using Confluent.Kafka;

namespace CarWash.Generator;

/// <summary>
/// Периодически публикует заказы в Kafka. Ключ сообщения — номер бокса.
/// </summary>
internal sealed class OrderGeneratorService(
    OrderGenerator generator,
    IProducer<int, string> producer,
    IConfiguration configuration,
    ILogger<OrderGeneratorService> logger) : BackgroundService
{
    private readonly string _topic = configuration["Kafka:Topic"]
        ?? throw new InvalidOperationException("Не задан топик заказов Kafka.");

    /// <inheritdoc />
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var seconds = configuration.GetValue<int>("Generator:IntervalSeconds");
        if (seconds <= 0)
            throw new InvalidOperationException("Интервал генерации должен быть положительным.");

        using var timer = new PeriodicTimer(TimeSpan.FromSeconds(seconds));
        logger.LogInformation("Генератор заказов запущен. Интервал: {Seconds} с", seconds);
        do
        {
            try
            {
                var order = await generator.GenerateAsync(stoppingToken);
                if (order is null)
                    continue;

                var message = new Message<int, string>
                {
                    Key = order.BoxNumber,
                    Value = JsonSerializer.Serialize(order, JsonSerializerOptions.Web)
                };
                await producer.ProduceAsync(_topic, message, stoppingToken);
                generator.MarkSent(order);
                logger.LogInformation("Отправлен заказ: автомобиль {CarId}, бокс {Box}", order.CarId, order.BoxNumber);
            }
            catch (KafkaException ex)
            {
                logger.LogWarning(ex, "Не удалось отправить заказ в топик «{Topic}». Код ошибки Kafka: {Code}",
                    _topic, ex.Error.Code);
            }
            catch (HttpRequestException ex)
            {
                logger.LogWarning(ex, "Не удалось получить данные автомойки. Повтор через {Seconds} с", seconds);
            }
            catch (OperationCanceledException) when (!stoppingToken.IsCancellationRequested)
            {
                logger.LogWarning("Истекло время ожидания ответа API");
            }
        }
        while (await timer.WaitForNextTickAsync(stoppingToken));
    }
}
