using System.Text.Json;
using Confluent.Kafka;
using EnterpriseDevelopment.Contracts.DTOs.Orders;
using EnterpriseDevelopment.Generator.Options;
using Microsoft.Extensions.Options;

namespace EnterpriseDevelopment.Generator.Services;

/// <summary>
/// Публикует сгенерированные заказы в Kafka
/// </summary>
/// <param name="producer">Клиент Kafka, управляемый контейнером зависимостей</param>
/// <param name="options">Настройки публикации заказов</param>
/// <param name="logger">Журнал публикации заказов</param>
public class KafkaOrderProducer(
    IProducer<Null, string> producer,
    IOptions<KafkaOptions> options,
    ILogger<KafkaOrderProducer> logger)
{
    /// <summary>
    /// Отправляет заказ в Kafka и ожидает подтверждение доставки
    /// </summary>
    /// <param name="order">Данные сгенерированного заказа</param>
    /// <param name="cancellationToken">Токен отмены ожидания доставки</param>
    public async Task ProduceAsync(CreateOrderDto order, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        var topic = options.Value.Topic;
        var message = new Message<Null, string> { Value = JsonSerializer.Serialize(order) };

        try
        {
            var result = await producer.ProduceAsync(topic, message, cancellationToken);
            logger.LogInformation("Заказ отправлен в Kafka, топик {Topic}, раздел {Partition}, смещение {Offset}",
                result.Topic, result.Partition.Value, result.Offset.Value);
        }
        catch (KafkaException exception)
        {
            logger.LogError(exception, "Ошибка отправки заказа в топик Kafka {Topic}, код {ErrorCode}",
                topic, exception.Error.Code);
            throw;
        }
    }
}
