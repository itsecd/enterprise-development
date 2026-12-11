using System.Text.Json;
using Confluent.Kafka;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using VetClinic.Contracts.Messages;

namespace VetClinic.Generator;

/// <summary>
/// Периодически генерирует контракты и публикует их в Kafka с повторами при сбое
/// </summary>
public sealed class GeneratorWorker(
    AppointmentGenerator generator,
    ProducerConfig config,
    IOptions<GenerationOptions> options,
    ILogger<GeneratorWorker> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        using var producer = new ProducerBuilder<string, string>(config).Build();
        var interval = TimeSpan.FromSeconds(options.Value.IntervalSeconds);

        while (!stoppingToken.IsCancellationRequested)
        {
            for (var index = 0; index < options.Value.BatchSize; index++)
            {
                var contract = generator.Generate();
                var message = new Message<string, string>
                {
                    Key = contract.ExternalId.ToString(),
                    Value = JsonSerializer.Serialize(contract, ContractSerialization.Options)
                };

                await PublishAsync(producer, message, stoppingToken);
            }

            await Task.Delay(interval, stoppingToken);
        }
    }

    private async Task PublishAsync(
        IProducer<string, string> producer,
        Message<string, string> message,
        CancellationToken cancellationToken)
    {
        var delaySeconds = 1;

        while (true)
        {
            try
            {
                await producer.ProduceAsync(AppointmentContract.Topic, message, cancellationToken);
                logger.LogInformation("Контракт {ExternalId} отправлен в Kafka", message.Key);
                return;
            }
            catch (KafkaException exception) when (!exception.Error.IsFatal)
            {
                logger.LogWarning(
                    exception,
                    "Kafka недоступна, контракт {ExternalId} будет отправлен повторно через {DelaySeconds} с",
                    message.Key,
                    delaySeconds);
                await Task.Delay(TimeSpan.FromSeconds(delaySeconds), cancellationToken);
                delaySeconds = Math.Min(delaySeconds * 2, 30);
            }
        }
    }
}
