using System.Text.Json;
using Confluent.Kafka;
using FitnessClub.Contracts.Interfaces;
using FitnessClub.Contracts.Messaging;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace FitnessClub.Infrastructure.Kafka;

public sealed class KafkaConsumerWorker<TDto>(
    KafkaOptions options,
    ILogger<KafkaConsumerWorker<TDto>> logger,
    IEntityEventHandler<TDto> eventHandler) : BackgroundService
{
    private static readonly JsonSerializerOptions _jsonOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        using var consumer = new ConsumerBuilder<string, string>(new ConsumerConfig
        {
            BootstrapServers = options.BootstrapServers,
            GroupId = options.GroupId,
            AutoOffsetReset = AutoOffsetReset.Earliest,
            EnableAutoCommit = false
        }).Build();

        consumer.Subscribe(options.Topic);

        try
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                var result = consumer.Consume(stoppingToken);
                var entityEvent = JsonSerializer.Deserialize<EntityChangedEvent<TDto>>(
                    result.Message.Value,
                    _jsonOptions);

                if (entityEvent is null)
                {
                    logger.LogWarning(
                        "Получено сообщение с пустым значением из топика {Topic}",
                        options.Topic);
                    continue;
                }

                await eventHandler.HandleAsync(entityEvent, stoppingToken);
                consumer.Commit(result);
            }
        }
        catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
        {
            if (logger.IsEnabled(LogLevel.Information))
            {
                logger.LogInformation("Остановка Kafka consumer для топика {Topic}", options.Topic);
            }
        }
        finally
        {
            consumer.Close();
        }
    }
}
