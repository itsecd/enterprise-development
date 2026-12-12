using System.ComponentModel.DataAnnotations;
using System.Text.Json;
using Confluent.Kafka;
using DryCleaning.Contracts;
using DryCleaning.Contracts.Dto;
using DryCleaning.Contracts.Interfaces;
using DryCleaning.Infrastructure.Postgres;
using Microsoft.EntityFrameworkCore;

namespace DryCleaning.Api.Messaging;

internal sealed class OrderConsumer(IConfiguration config, IServiceScopeFactory scopes, ILogger<OrderConsumer> log)
    : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken token)
    {
        var settings = new ConsumerConfig
        {
            BootstrapServers = config.GetConnectionString("kafka"),
            GroupId = "drycleaning-api",
            AutoOffsetReset = AutoOffsetReset.Earliest,
            EnableAutoCommit = false
        };
        while (!token.IsCancellationRequested)
        {
            using var consumer = new ConsumerBuilder<string, string>(settings).Build();
            consumer.Subscribe(OrderStream.Topic);
            try
            {
                while (!token.IsCancellationRequested)
                {
                    var record = consumer.Consume(token);
                    try
                    {
                        if (!Guid.TryParse(record.Message.Key, out var key) || record.Message.Value is null)
                            throw new ValidationException("Отсутствует UUID или тело заказа");
                        var order = JsonSerializer.Deserialize<OrderCreateDto>(record.Message.Value)
                            ?? throw new JsonException("Отсутствует заказ");
                        await SaveAsync(key, order, token);
                        log.LogInformation("Обработан заказ {Key}", key);
                    }
                    catch (Exception ex) when (ex is ValidationException or JsonException)
                    {
                        log.LogWarning(ex, "Отклонено сообщение {Offset}", record.TopicPartitionOffset);
                    }
                    consumer.Commit(record);
                }
            }
            catch (Exception ex) when (ex is KafkaException { Error.IsFatal: false } or Npgsql.NpgsqlException or DbUpdateException or Microsoft.EntityFrameworkCore.Storage.RetryLimitExceededException or TimeoutException)
            {
                log.LogWarning(ex, "Повтор подключения через 3 секунды");
                await Task.Delay(TimeSpan.FromSeconds(3), token);
            }
            finally
            {
                consumer.Close();
            }
        }
    }

    private async Task SaveAsync(Guid key, OrderCreateDto order, CancellationToken token)
    {
        await using var scope = scopes.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<DryCleaningDbContext>();
        var strategy = db.Database.CreateExecutionStrategy();
        await strategy.ExecuteAsync(async () =>
        {
            db.ChangeTracker.Clear();
            await using var transaction = await db.Database.BeginTransactionAsync(token);
            var inserted = await db.Database.ExecuteSqlInterpolatedAsync(
                $"INSERT INTO processed_order_messages (id) VALUES ({key}) ON CONFLICT DO NOTHING", token);
            if (inserted == 1)
                await scope.ServiceProvider.GetRequiredService<IOrderService>().AddAsync(order);
            await transaction.CommitAsync(token);
        });
    }
}
