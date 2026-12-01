using System.Net;
using System.Text;
using FitnessGym.Api.Controllers;
using FitnessGym.Contracts.Generation;
using FitnessGym.Generator;
using FitnessGym.Tests.PostgreSql;
using FitnessGym.Tests.Integration;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using RabbitMQ.Client;

namespace FitnessGym.Tests.Generation;

[Collection("Aspire")]
[Trait("Category", "Integration")]
public class RabbitMqIntegrationTests(AspireFixture fixture)
{
    [Fact]
    public async Task QueuedBatchesShouldSurviveApiRestartAndInvalidMessagesShouldBeRejected()
    {
        await using var database = await PostgreSqlDatabase.CreateAsync(fixture.ConnectionString);
        var queue = $"fitnessgym_test_{Guid.NewGuid():N}";
        var token = TestContext.Current.CancellationToken;
        var connectionString = fixture.RabbitMqConnectionString;
        await using var connection = await new ConnectionFactory { Uri = new Uri(connectionString) }.CreateConnectionAsync(token);
        await using var channel = await connection.CreateChannelAsync(cancellationToken: token);
        await using var publisher = new RabbitMqBatchPublisher(connectionString, queue, NullLogger<RabbitMqBatchPublisher>.Instance);
        var batch = new ClubDataGenerator(55).CreateBatch(2, new DateTime(2026, 11, 12));
        try
        {
            // Сообщения отправляются до старта API: durable-очередь не требует работающего получателя.
            await publisher.PublishAsync(batch, token);
            await publisher.PublishAsync(batch, token);
            // Новый MessageId с теми же паспортами — конфликт данных, а не повтор доставки.
            await publisher.PublishAsync(batch with { MessageId = Guid.NewGuid() }, token);
            await channel.BasicPublishAsync("", queue, Encoding.UTF8.GetBytes("не JSON"), token);
            await channel.BasicPublishAsync("", queue, Encoding.UTF8.GetBytes("{\"messageId\":\"00000000-0000-0000-0000-000000000000\"}"), token);
            await using (var api = CreateApi(database, connectionString, queue))
            {
                using var client = api.CreateClient();
                await WaitUntilAsync(async () => await ImportedCountAsync(database) == 1, token);
                await WaitUntilAsync(async () => (await channel.QueueDeclarePassiveAsync(queue + ".rejected", token)).MessageCount == 3, token);
                Assert.Equal(HttpStatusCode.OK, (await client.GetAsync("/health", token)).StatusCode);
                var clients = await client.GetStringAsync("/api/clients", token);
                Assert.Contains(batch.Clients[0].PassportNumber, clients);
            }
            await publisher.PublishAsync(batch, token);
            await publisher.PublishAsync(new ClubDataGenerator(56).CreateBatch(1, new DateTime(2026, 11, 12)), token);
            await using (var api = CreateApi(database, connectionString, queue))
            {
                using var client = api.CreateClient();
                await WaitUntilAsync(async () => await ImportedCountAsync(database) == 2, token);
                await using var context = database.CreateContext();
                Assert.Equal(15, await context.Clients.CountAsync(token));
                Assert.Equal(32, await context.Sessions.CountAsync(token));
            }
        }
        finally
        {
            await channel.QueueDeleteAsync(queue, cancellationToken: token);
            await channel.QueueDeleteAsync(queue + ".rejected", cancellationToken: token);
        }
    }

    [Fact]
    public async Task PublisherAndConsumerShouldRetryInitialConnectionAndRecoverAfterDisconnect()
    {
        await using var database = await PostgreSqlDatabase.CreateAsync(fixture.ConnectionString);
        var queue = $"fitnessgym_test_{Guid.NewGuid():N}";
        var token = TestContext.Current.CancellationToken;
        var connectionString = fixture.RabbitMqConnectionString;
        await using var control = await new ConnectionFactory { Uri = new Uri(connectionString) }.CreateConnectionAsync(token);
        await using var channel = await control.CreateChannelAsync(cancellationToken: token);
        await using var proxy = new RabbitMqProxy(new Uri(connectionString));
        await using var publisher = new RabbitMqBatchPublisher(proxy.ConnectionString, queue, NullLogger<RabbitMqBatchPublisher>.Instance);
        try
        {
            await using var api = CreateApi(database, proxy.ConnectionString, queue);
            using var client = api.CreateClient();
            var batch = new ClubDataGenerator(55).CreateBatch(1, new DateTime(2026, 11, 12));
            var sending = publisher.PublishAsync(batch, token);
            await Task.Delay(1200, token);
            Assert.False(sending.IsCompleted);
            Assert.Equal(HttpStatusCode.ServiceUnavailable, (await client.GetAsync("/health", token)).StatusCode);
            proxy.Start();
            await sending.WaitAsync(TimeSpan.FromSeconds(30), token);
            await WaitUntilAsync(async () => await ImportedCountAsync(database) == 1, token);

            await proxy.StopAsync();
            await WaitUntilAsync(async () => (await client.GetAsync("/health", token)).StatusCode == HttpStatusCode.ServiceUnavailable, token);
            var next = new ClubDataGenerator(56).CreateBatch(1, new DateTime(2026, 11, 12));
            var resending = publisher.PublishAsync(next, token);
            await Task.Delay(1200, token);
            Assert.False(resending.IsCompleted);
            proxy.Start();
            await resending.WaitAsync(TimeSpan.FromSeconds(45), token);
            await WaitUntilAsync(async () => await ImportedCountAsync(database) == 2, token);
            Assert.Equal(HttpStatusCode.OK, (await client.GetAsync("/health", token)).StatusCode);
            await using var context = database.CreateContext();
            Assert.Equal(14, await context.Clients.CountAsync(token));
        }
        finally
        {
            await channel.QueueDeleteAsync(queue, cancellationToken: token);
            await channel.QueueDeleteAsync(queue + ".rejected", cancellationToken: token);
        }
    }

    [Fact]
    public async Task DatabaseFailureShouldKeepMessageQueuedAndConsumerShouldContinueAfterRecovery()
    {
        await using var database = await PostgreSqlDatabase.CreateAsync(fixture.ConnectionString);
        await using var context = database.CreateContext();
        var queue = $"fitnessgym_test_{Guid.NewGuid():N}";
        var token = TestContext.Current.CancellationToken;
        var connectionString = fixture.RabbitMqConnectionString;
        await using var connection = await new ConnectionFactory { Uri = new Uri(connectionString) }.CreateConnectionAsync(token);
        await using var channel = await connection.CreateChannelAsync(cancellationToken: token);
        await using var publisher = new RabbitMqBatchPublisher(connectionString, queue, NullLogger<RabbitMqBatchPublisher>.Instance);
        await context.Database.ExecuteSqlRawAsync("""
            ALTER TABLE "TrainingSessions" ADD CONSTRAINT "RejectGeneratedTestData" CHECK ("Id" < 100)
            """, token);
        var batch = new ClubDataGenerator(55).CreateBatch(1, new DateTime(2026, 11, 12));
        try
        {
            await using var api = CreateApi(database, connectionString, queue);
            using var client = api.CreateClient();
            await WaitUntilAsync(async () => (await client.GetAsync("/health", token)).StatusCode == HttpStatusCode.OK, token);
            await publisher.PublishAsync(batch, token);

            // После ошибки БД получатель закрывает канал, а неподтверждённое сообщение возвращается в очередь.
            await WaitUntilAsync(async () =>
            {
                var state = await channel.QueueDeclarePassiveAsync(queue, token);
                return state.ConsumerCount == 0 && state.MessageCount == 1;
            }, token);
            Assert.Empty(await context.ProcessedGenerationBatches.ToListAsync(token));
            Assert.Equal(12, await context.Clients.CountAsync(token));
            Assert.Equal(12, await context.Trainers.CountAsync(token));
            Assert.Equal(26, await context.Sessions.CountAsync(token));
            Assert.Equal(0u, (await channel.QueueDeclarePassiveAsync(queue + ".rejected", token)).MessageCount);

            // Убираем причину сбоя без повторной отправки пакета и без перезапуска API.
            await context.Database.ExecuteSqlRawAsync("""
                ALTER TABLE "TrainingSessions" DROP CONSTRAINT "RejectGeneratedTestData"
                """, token);
            await WaitUntilAsync(async () => await ImportedCountAsync(database) == 1, token);
            Assert.Equal(batch.MessageId, (await context.ProcessedGenerationBatches.SingleAsync(token)).Id);
            Assert.Equal(13, await context.Clients.CountAsync(token));
            Assert.Equal(13, await context.Trainers.CountAsync(token));
            Assert.Equal(28, await context.Sessions.CountAsync(token));

            // Следующий пакет подтверждает, что цикл приёма продолжает работать после ошибки.
            var next = new ClubDataGenerator(56).CreateBatch(1, new DateTime(2026, 11, 12));
            await publisher.PublishAsync(next, token);
            await WaitUntilAsync(async () => await ImportedCountAsync(database) == 2, token);
            Assert.Equal(14, await context.Clients.CountAsync(token));
            Assert.Equal(14, await context.Trainers.CountAsync(token));
            Assert.Equal(30, await context.Sessions.CountAsync(token));
            Assert.Equal(HttpStatusCode.OK, (await client.GetAsync("/health", token)).StatusCode);
        }
        finally
        {
            await channel.QueueDeleteAsync(queue, cancellationToken: token);
            await channel.QueueDeleteAsync(queue + ".rejected", cancellationToken: token);
        }
    }

    private static WebApplicationFactory<ClientsController> CreateApi(PostgreSqlDatabase database, string broker, string queue) =>
        new WebApplicationFactory<ClientsController>().WithWebHostBuilder(builder =>
        {
            builder.UseSetting("ConnectionStrings:fitnessgym", database.ConnectionString);
            builder.UseSetting("ConnectionStrings:rabbitmq", broker);
            builder.UseSetting("RabbitMq:QueueName", queue);
            builder.UseSetting("RabbitMq:RetryDelaySeconds", "1");
            builder.UseSetting("Logging:LogLevel:Default", "Error");
        });

    private static async Task<int> ImportedCountAsync(PostgreSqlDatabase database)
    {
        await using var context = database.CreateContext();
        return await context.ProcessedGenerationBatches.CountAsync(TestContext.Current.CancellationToken);
    }

    private static async Task WaitUntilAsync(Func<Task<bool>> condition, CancellationToken token)
    {
        using var timeout = CancellationTokenSource.CreateLinkedTokenSource(token);
        timeout.CancelAfter(TimeSpan.FromSeconds(45));
        while (!await condition())
        {
            await Task.Delay(100, timeout.Token);
        }
    }
}
