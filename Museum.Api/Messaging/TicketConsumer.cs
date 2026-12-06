using System.Text.Json;
using Confluent.Kafka;
using Museum.Contracts.Messages;

namespace Museum.Api.Messaging;

/// <summary>
/// Читает контракты билетов из Kafka и передаёт их на сохранение
/// </summary>
public sealed class TicketConsumer(
    IConfiguration configuration,
    IServiceScopeFactory scopeFactory,
    ILogger<TicketConsumer> logger) : BackgroundService
{
    private const string Topic = "museum-tickets";
    private static readonly TimeSpan RetryDelay = TimeSpan.FromSeconds(3);

    /// <summary>
    /// Обрабатывает сообщения до остановки сервера
    /// </summary>
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var config = new ConsumerConfig
        {
            BootstrapServers = configuration.GetConnectionString("kafka")
                ?? throw new InvalidOperationException("Не задана строка подключения Kafka"),
            GroupId = "museum-api-tickets",
            AutoOffsetReset = AutoOffsetReset.Earliest,
            EnableAutoCommit = false
        };

        using var consumer = new ConsumerBuilder<string, string>(config).Build();
        consumer.Subscribe(Topic);

        try
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                ConsumeResult<string, string> result;

                try
                {
                    result = consumer.Consume(stoppingToken);
                }
                catch (ConsumeException ex) when (!ex.Error.IsFatal)
                {
                    logger.LogWarning(ex, "Повторяем чтение из Kafka через 3 секунды");
                    await Task.Delay(RetryDelay, stoppingToken);
                    continue;
                }

                TicketContract contract;
                try
                {
                    contract = JsonSerializer.Deserialize<TicketContract>(result.Message.Value)
                        ?? throw new JsonException("Получен пустой контракт билета");
                }
                catch (JsonException ex)
                {
                    logger.LogWarning(ex,
                        "Пропущено сообщение {MessageKey} с некорректным JSON",
                        result.Message.Key);
                    consumer.Commit(result);
                    continue;
                }

                await using var scope = scopeFactory.CreateAsyncScope();
                var store = scope.ServiceProvider.GetRequiredService<TicketContractStore>();

                if (await store.SaveAsync(contract, stoppingToken))
                {
                    logger.LogInformation("Билет {MessageKey} сохранён в MySQL",
                        result.Message.Key);
                }
                else
                {
                    logger.LogWarning(
                        "Билет {MessageKey} пропущен: экскурсия {TourId} отсутствует",
                        result.Message.Key, contract.TourId);
                }

                consumer.Commit(result);
            }
        }
        catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
        {
        }
        finally
        {
            consumer.Close();
        }
    }
}
