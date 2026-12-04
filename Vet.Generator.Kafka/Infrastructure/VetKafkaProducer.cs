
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
            foreach (var veterinarianGroup in batch.GroupBy(appointment => appointment.VeterinarianId))
            {
                _producer.Produce(_topic, new Message<int, IList<AppointmentCreateUpdateDto>>
                {
                    Key = veterinarianGroup.Key,
                    Value = [.. veterinarianGroup]
                }, HandleDeliveryReport);
            }

            _producer.Flush(cancellationToken);
            logger.LogInformation("Batch of {Count} appointments has been flushed to {Topic}", batch.Count, _topic);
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

        await Task.CompletedTask;
    }

    private void HandleDeliveryReport(DeliveryReport<int, IList<AppointmentCreateUpdateDto>> report)
    {
        if (!report.Error.IsError)
        {
            logger.LogInformation("Delivered message with key {Key} to {Topic}, partition {Partition}, offset {Offset}",
                report.Message.Key, report.Topic, report.Partition, report.Offset);
            return;
        }

        logger.LogError("Failed to deliver message with key {Key} to {Topic}: {Reason}",
            report.Message.Key, report.Topic, report.Error.Reason);
        SendToDlt(report);
    }

    private void SendToDlt(DeliveryReport<int, IList<AppointmentCreateUpdateDto>> report)
    {
        var message = report.Message;
        message.Headers ??= [];
        message.Headers.Add("dlt-origin-topic", Encoding.UTF8.GetBytes(report.Topic));
        message.Headers.Add("dlt-error-reason", Encoding.UTF8.GetBytes(report.Error.Reason));

        try
        {
            var delivery = _producer.ProduceAsync(_dltTopic, message).GetAwaiter().GetResult();
            logger.LogInformation("Message with key {Key} routed to DLT {DltTopic}, partition {Partition}, offset {Offset}",
                message.Key, _dltTopic, delivery.Partition, delivery.Offset);
        }
        catch (Exception exception)
        {
            logger.LogError(exception, "Failed to route message with key {Key} to DLT {DltTopic}", message.Key, _dltTopic);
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
