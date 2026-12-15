using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using AutoService.Contracts;
using Microsoft.EntityFrameworkCore;
using RabbitMQ.Client;

namespace AutoService.IntegrationTests;

/// <summary>Проверяет генерацию, доставку и сохранение заказов через RabbitMQ.</summary>
/// <param name="fixture">Изолированная среда Aspire.</param>
[Collection(nameof(SqlServerApiCollection))]
public sealed class RabbitMqOrderTests(SqlServerApiFixture fixture)
{
    [Fact]
    public async Task AspireGeneratorPublishesOrdersThatReachSqlServer()
    {
        var ct = TestContext.Current.CancellationToken;
        var before = await GetOrdersAsync(ct);
        var cars = await fixture.Client.GetFromJsonAsync<CarResponse[]>("/api/cars", ct);
        var mechanics = await fixture.Client.GetFromJsonAsync<MechanicResponse[]>("/api/mechanics", ct);
        var workTypes = await fixture.Client.GetFromJsonAsync<WorkTypeResponse[]>("/api/work-types", ct);

        await fixture.RunGeneratorAsync(ct);
        await WaitUntilAsync(async token => (await GetOrdersAsync(token)).Length >= before.Length + 3, ct);

        var imported = NewOrders(before, await GetOrdersAsync(ct));
        Assert.Equal(3, imported.Length);
        foreach (var order in imported)
        {
            Assert.Equal(order.ClientId, cars!.Single(car => car.Id == order.CarId).ClientId);
            var specialization = mechanics!.Single(mechanic => mechanic.Id == order.MechanicId).Specialization;
            Assert.All(order.WorkTypeIds, id => Assert.Equal(specialization, workTypes!.Single(work => work.Id == id).Category));
        }

        await DeleteOrdersAsync(imported, ct);
    }

    [Fact]
    public async Task ConsumerDeduplicatesValidOrdersAndDeadLettersInvalidOnes()
    {
        var ct = TestContext.Current.CancellationToken;
        var before = await GetOrdersAsync(ct);
        var factory = new ConnectionFactory { Uri = new Uri(await fixture.GetRabbitConnectionStringAsync(ct)) };
        await using var connection = await factory.CreateConnectionAsync(ct);
        var options = new CreateChannelOptions(publisherConfirmationsEnabled: true, publisherConfirmationTrackingEnabled: true);
        await using var channel = await connection.CreateChannelAsync(options, ct);

        var order = new OrderInput
        {
            CarId = 1,
            ClientId = 1,
            MechanicId = 1,
            WorkTypeIds = [1],
            ReceiptDate = new DateTimeOffset(2026, 11, 20, 12, 0, 0, TimeSpan.Zero)
        };
        var original = new GeneratedOrderMessage { MessageId = Guid.NewGuid(), Order = order };
        var invalid = new GeneratedOrderMessage { MessageId = Guid.NewGuid(), Order = order with { ClientId = int.MaxValue } };
        var last = new GeneratedOrderMessage { MessageId = Guid.NewGuid(), Order = order };
        await PublishAsync(channel, original, ct);
        await PublishAsync(channel, original, ct);
        await PublishAsync(channel, invalid, ct);
        await PublishAsync(channel, last, ct);

        await using var db = await fixture.CreateDbContextAsync(ct);
        await WaitUntilAsync(token => db.OrderImportReceipts.AnyAsync(receipt => receipt.MessageId == last.MessageId, token), ct);

        Assert.True(await db.OrderImportReceipts.AnyAsync(receipt => receipt.MessageId == original.MessageId, ct));
        Assert.False(await db.OrderImportReceipts.AnyAsync(receipt => receipt.MessageId == invalid.MessageId, ct));
        var rejected = await channel.BasicGetAsync(OrderQueueNames.Rejected, autoAck: true, ct);
        Assert.NotNull(rejected);
        Assert.Equal(invalid.MessageId.ToString("D"), rejected.BasicProperties.MessageId);

        var imported = NewOrders(before, await GetOrdersAsync(ct));
        Assert.Equal(2, imported.Length);
        await DeleteOrdersAsync(imported, ct);
    }

    private static Task PublishAsync(IChannel channel, GeneratedOrderMessage message, CancellationToken ct)
    {
        var properties = new BasicProperties { MessageId = message.MessageId.ToString("D"), Persistent = true };
        return channel.BasicPublishAsync("", OrderQueueNames.Incoming, mandatory: true, properties,
            JsonSerializer.SerializeToUtf8Bytes(message, JsonSerializerOptions.Web), ct).AsTask();
    }

    private async Task<OrderResponse[]> GetOrdersAsync(CancellationToken ct)
    {
        return await fixture.Client.GetFromJsonAsync<OrderResponse[]>("/api/orders", ct) ?? [];
    }

    private static OrderResponse[] NewOrders(OrderResponse[] before, OrderResponse[] after)
    {
        var ids = before.Select(order => order.Id).ToHashSet();

        return [.. after.Where(order => !ids.Contains(order.Id))];
    }

    private async Task DeleteOrdersAsync(OrderResponse[] orders, CancellationToken ct)
    {
        foreach (var order in orders)
        {
            using var response = await fixture.Client.DeleteAsync($"/api/orders/{order.Id}", ct);
            Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        }
    }

    private static async Task WaitUntilAsync(Func<CancellationToken, Task<bool>> condition, CancellationToken ct)
    {
        using var timeout = CancellationTokenSource.CreateLinkedTokenSource(ct);
        timeout.CancelAfter(TimeSpan.FromSeconds(45));
        var token = timeout.Token;
        while (!await condition(token))
        {
            await Task.Delay(TimeSpan.FromMilliseconds(250), token);
        }
    }
}
