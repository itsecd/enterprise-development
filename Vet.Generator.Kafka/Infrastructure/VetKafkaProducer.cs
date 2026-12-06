
using Confluent.Kafka;
using Microsoft.Extensions.Options;
using System.Text;
using Vet.Contracts.Dtos;

namespace Vet.Generator.Kafka.Infrastructure;

/// <summary>
/// Продюсер пакетов записей на приём в Kafka
/// </summary>
/// <param name="producer">Kafka producer</param>
/// <param name="options">Настройки Kafka</param>
/// <param name="logger">Логгер продюсера</param>
public sealed class VetKafkaProducer(
    IProducer<int, IList<AppointmentCreateUpdateDto>> producer,
    IOptions<KafkaOptions> options,
    ILogger<VetKafkaProducer> logger) : IDisposable
{
    private readonly string _topic = options.Value.Topic;
    private readonly string _dltTopic = options.Value.DltTopic;
    private readonly IProducer<int, IList<AppointmentCreateUpdateDto>> _producer = producer;

    /// <summary>
    /// Отправляет пакет записей в Kafka
    /// </summary>
    /// <param name="batch">Пакет записей на приём</param>
    /// <param name="cancellationToken">Токен отмены операции</param>
    /// <returns>Асинхронная задача отправки</returns>
    public async Task SendAsync(IList<AppointmentCreateUpdateDto> batch, CancellationToken cancellationToken)
    {
        logger.LogInformation("Sending a batch of {Count} appointments to {Topic}", batch.Count, _topic);
        try
        {
            var sendTasks = batch
                .GroupBy(appointment => appointment.VeterinarianId)
                .Select(async veterinarianGroup =>
                {
                    var message = new Message<int, IList<AppointmentCreateUpdateDto>>
                    {
                        Key = veterinarianGroup.Key,
                        Value = [.. veterinarianGroup]
                    };

                    try
                    {
                        var delivery = await _producer.ProduceAsync(_topic, message, cancellationToken);
                        logger.LogInformation(
                            "Delivered message with key {Key} to {Topic}, partition {Partition}, offset {Offset}",
                            delivery.Message.Key,
                            delivery.Topic,
                            delivery.Partition,
                            delivery.Offset);
                    }
                    catch (ProduceException<int, IList<AppointmentCreateUpdateDto>> exception)
                    {
                        await SendToDltAsync(message, exception.Error.Reason, cancellationToken);
                        throw;
                    }
                });

            await Task.WhenAll(sendTasks);
            logger.LogInformation("Batch of {Count} appointments has been sent to {Topic}", batch.Count, _topic);
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            logger.LogInformation("Sending batch to {Topic} was cancelled", _topic);
        }
        catch (Exception exception)
        {
            logger.LogError(exception, "Failed to send batch to {Topic}", _topic);
            throw;
        }
    }

    private async Task SendToDltAsync(
        Message<int, IList<AppointmentCreateUpdateDto>> message,
        string reason,
        CancellationToken cancellationToken)
    {
        message.Headers ??= [];
        message.Headers.Add("dlt-origin-topic", Encoding.UTF8.GetBytes(_topic));
        message.Headers.Add("dlt-error-reason", Encoding.UTF8.GetBytes(reason));

        try
        {
            var delivery = await _producer.ProduceAsync(_dltTopic, message, cancellationToken);
            logger.LogInformation(
                "Message with key {Key} routed to DLT {DltTopic}, partition {Partition}, offset {Offset}",
                message.Key, _dltTopic, delivery.Partition, delivery.Offset);
        }
        catch (Exception exception)
        {
            logger.LogError(exception, "Failed to route message with key {Key} to DLT {DltTopic}", message.Key, _dltTopic);
            throw;
        }
    }

    /// <summary>
    /// Освобождает ресурсы Kafka producer
    /// </summary>
    /// <returns>Нет возвращаемого значения</returns>
    public void Dispose()
    {
        _producer.Flush(TimeSpan.FromSeconds(5));
        _producer.Dispose();
    }
}
