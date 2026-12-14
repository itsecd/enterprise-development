using System.Text.Json;
using Confluent.Kafka;
using Microsoft.Extensions.Options;

namespace CarWash.Generator;

/// <summary>
/// Периодически публикует заказы в Kafka. Ключ сообщения — номер бокса.
/// </summary>
internal sealed class OrderGeneratorService(
    OrderGenerator generator,
    IProducer<int, string> producer,
    IConfiguration configuration,
    IOptions<GeneratorOptions> options,
    ILogger<OrderGeneratorService> logger) : BackgroundService
{
    private readonly int _intervalSeconds = options.Value.IntervalSeconds;
    private readonly string _topic = configuration["Kafka:Topic"]
        ?? throw new InvalidOperationException("Не задан топик заказов Kafka.");

    /// <inheritdoc />
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        using var timer = new PeriodicTimer(TimeSpan.FromSeconds(_intervalSeconds));
        logger.LogInformation("Генератор заказов запущен. Интервал: {Seconds} с", _intervalSeconds);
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
                logger.LogWarning(ex, "Не удалось получить данные автомойки. Повтор через {Seconds} с", _intervalSeconds);
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                return;
            }
            catch (OperationCanceledException)
            {
                logger.LogWarning("Истекло время ожидания ответа API");
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Не удалось сформировать или отправить заказ. Повтор на следующем такте генератора.");
            }
        }
        while (await timer.WaitForNextTickAsync(stoppingToken));
    }
}
