using System.ComponentModel.DataAnnotations;
using System.Text.Json;
using CarWash.Contracts.Requests;
using CarWash.Contracts.Services;
using Confluent.Kafka;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace CarWash.Infrastructure.Kafka;

/// <summary>
/// Получает заказы из Kafka и передаёт их сервису приложения.
/// </summary>
internal sealed class OrderConsumer(
    IConsumer<Ignore, string> consumer,
    IProducer<Null, string> rejectedOrders,
    IServiceScopeFactory scopeFactory,
    IConfiguration configuration,
    ILogger<OrderConsumer> logger) : BackgroundService
{
    private readonly string _topic = configuration["Kafka:Topic"]
        ?? throw new InvalidOperationException("Не задан топик заказов Kafka.");

    /// <inheritdoc />
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        consumer.Subscribe(_topic);
        logger.LogInformation("Запущено чтение заказов из топика Kafka «{Topic}»", _topic);
        try
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    var record = consumer.Consume(stoppingToken);
                    await ProcessAsync(record, stoppingToken);
                    consumer.Commit(record);
                }
                catch (KafkaException ex)
                {
                    if (ex.Error.Code == ErrorCode.UnknownTopicOrPart)
                        logger.LogWarning("Топик Kafka «{Topic}» или его раздел пока недоступен. Повтор через 2 с", _topic);
                    else
                        logger.LogWarning(ex, "Ошибка Kafka в топике «{Topic}». Код: {Code}. Повтор через 2 с",
                            _topic, ex.Error.Code);
                    await Task.Delay(TimeSpan.FromSeconds(2), stoppingToken);
                }
            }
        }
        catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
        {
            logger.LogInformation("Получение заказов остановлено");
        }
        finally
        {
            consumer.Close();
        }
    }

    private async Task ProcessAsync(ConsumeResult<Ignore, string> record, CancellationToken cancellationToken)
    {
        const int maxAttempts = 3;
        for (var attempt = 1; attempt <= maxAttempts; attempt++)
        {
            try
            {
                var order = JsonSerializer.Deserialize<OrderRequest>(record.Message.Value, JsonSerializerOptions.Web)
                    ?? throw new JsonException("Пустой заказ.");
                Validator.ValidateObject(order, new ValidationContext(order), validateAllProperties: true);

                await using var scope = scopeFactory.CreateAsyncScope();
                var service = scope.ServiceProvider.GetRequiredService<IOrderService>();
                var saved = await service.CreateAsync(order, cancellationToken);
                logger.LogInformation("Заказ {OrderId} сохранён, бокс {Box}", saved.Id, saved.BoxNumber);
                return;
            }
            catch (Exception ex) when (ex is JsonException or ValidationException)
            {
                logger.LogWarning(ex, "Неверный формат заказа. Раздел {Partition}, смещение {Offset}",
                    record.Partition.Value, record.Offset.Value);
                break;
            }
            catch (Exception ex) when (!cancellationToken.IsCancellationRequested)
            {
                logger.LogError(ex, "Не удалось сохранить заказ {Offset}, попытка {Attempt}",
                    record.TopicPartitionOffset, attempt);
                if (attempt < maxAttempts)
                    await Task.Delay(TimeSpan.FromSeconds(attempt), cancellationToken);
            }
        }

        try
        {
            await rejectedOrders.ProduceAsync($"{_topic}-dlt",
                new Message<Null, string> { Value = record.Message.Value }, cancellationToken);
            logger.LogWarning("Отклонённый заказ отправлен в топик «{Topic}-dlt»", _topic);
        }
        catch (KafkaException ex)
        {
            cancellationToken.ThrowIfCancellationRequested();
            // После исчерпания попыток Kafka подтверждаем запись без возврата к ней.
            logger.LogCritical(ex,
                "Не удалось отправить заказ в «{Topic}-dlt». Заказ пропущен. Исходная запись: {Position}",
                _topic, record.TopicPartitionOffset);
        }
    }
}
