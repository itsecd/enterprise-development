using System.Text;
using System.Text.Json;
using Confluent.Kafka;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Confluent.Kafka.Admin;
using VetClinic.Application.Services;
using VetClinic.Contracts.Messages;

namespace VetClinic.Infrastructure.Kafka;

/// <summary>
/// Читает контракты из Kafka и сохраняет их в PostgreSQL
/// </summary>
public sealed class AppointmentConsumer(
    ConsumerConfig config,
    IServiceScopeFactory scopeFactory,
    ILogger<AppointmentConsumer> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        using var rejectedMessages = new ProducerBuilder<string, string>(new ProducerConfig
        {
            BootstrapServers = config.BootstrapServers,
            AllowAutoCreateTopics = true,
            EnableIdempotence = true,
            MessageTimeoutMs = 5000,
            BrokerAddressFamily = BrokerAddressFamily.V4
        }).Build();

        var delaySeconds = 1;

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                await EnsureTopicsAsync(stoppingToken);

                using var consumer = new ConsumerBuilder<string, string>(config)
                    .SetErrorHandler((_, error) =>
                    {
                        if (error.Code == ErrorCode.Local_AllBrokersDown)
                        {
                            logger.LogWarning("Kafka недоступна, консьюмер повторяет подключение");
                        }
                    })
                    .Build();

                try
                {
                    consumer.Subscribe(AppointmentContract.Topic);

                    while (!stoppingToken.IsCancellationRequested)
                    {
                        var record = consumer.Consume(stoppingToken);

                        try
                        {
                            await ImportAsync(record.Message, stoppingToken);
                        }
                        catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
                        {
                            throw;
                        }
                        catch (Exception exception)
                        {
                            await SendToDeadLetterAsync(rejectedMessages, record, stoppingToken);
                            logger.LogError(
                                exception,
                                "Контракт {Key} отправлен в {Topic}: {Reason}",
                                record.Message.Key,
                                AppointmentContract.DeadLetterTopic,
                                exception.Message);
                        }

                        consumer.Commit(record);
                        delaySeconds = 1;
                    }
                }
                finally
                {
                    consumer.Close();
                }
            }
            catch (Exception exception) when (!stoppingToken.IsCancellationRequested)
            {
                logger.LogWarning(
                    exception,
                    "Ошибка чтения Kafka, повтор через {DelaySeconds} с",
                    delaySeconds);
                await Task.Delay(TimeSpan.FromSeconds(delaySeconds), stoppingToken);
                delaySeconds = Math.Min(delaySeconds * 2, 30);
            }
        }
    }

    private async Task EnsureTopicsAsync(CancellationToken cancellationToken)
    {
        using var admin = new AdminClientBuilder(new AdminClientConfig
        {
            BootstrapServers = config.BootstrapServers
        }).Build();

        try
        {
            await admin.CreateTopicsAsync(
                [
                    new TopicSpecification
                    {
                        Name = AppointmentContract.Topic,
                        NumPartitions = 1,
                        ReplicationFactor = 1
                    },
                    new TopicSpecification
                    {
                        Name = AppointmentContract.DeadLetterTopic,
                        NumPartitions = 1,
                        ReplicationFactor = 1
                    }
                ],
                new CreateTopicsOptions { RequestTimeout = TimeSpan.FromSeconds(5) }).WaitAsync(cancellationToken);
        }
        catch (CreateTopicsException exception) when (exception.Results.All(
            result => result.Error.Code is ErrorCode.NoError or ErrorCode.TopicAlreadyExists))
        {
        }
    }

    private static Task SendToDeadLetterAsync(
        IProducer<string, string> producer,
        ConsumeResult<string, string> record,
        CancellationToken cancellationToken)
    {
        return producer.ProduceAsync(
            AppointmentContract.DeadLetterTopic,
            new Message<string, string>
            {
                Key = record.Message.Key,
                Value = record.Message.Value,
                Headers = new Headers
                {
                    { "source-offset", Encoding.UTF8.GetBytes(record.TopicPartitionOffset.ToString()) }
                }
            },
            cancellationToken);
    }

    private async Task ImportAsync(Message<string, string> message, CancellationToken cancellationToken)
    {
        var contract = JsonSerializer.Deserialize<AppointmentContract>(
            message.Value ?? string.Empty,
            ContractSerialization.Options)
            ?? throw new JsonException("Сообщение не содержит контракт.");

        await using var scope = scopeFactory.CreateAsyncScope();
        var import = scope.ServiceProvider.GetRequiredService<AppointmentImportService>();

        if (await import.ImportAsync(contract, cancellationToken))
        {
            logger.LogInformation("Контракт {ExternalId} сохранён", contract.ExternalId);
        }
        else
        {
            logger.LogInformation("Контракт {ExternalId} уже был обработан", contract.ExternalId);
        }
    }
}
