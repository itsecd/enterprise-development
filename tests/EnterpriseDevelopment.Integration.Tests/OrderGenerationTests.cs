using System.Text.Json;
using Aspire.Hosting;
using Aspire.Hosting.ApplicationModel;
using Aspire.Hosting.Testing;
using Confluent.Kafka;
using Npgsql;

namespace EnterpriseDevelopment.Integration.Tests;

[Trait("Category", "Integration")]
public class OrderGenerationTests(AspireFixture fixture) : IClassFixture<AspireFixture>
{
    private const string SkipReason = "Для запуска с Docker установите RUN_ASPIRE_INTEGRATION_TESTS=1";
    public static bool DockerTestsEnabled => AspireFixture.Enabled;

    [Fact(Skip = SkipReason, SkipUnless = nameof(DockerTestsEnabled))]
    public async Task ApiAppliesMigrationsToTestDatabase()
    {
        var token = TestContext.Current.CancellationToken;
        await using var connection = new NpgsqlConnection(fixture.ConnectionString);
        await connection.OpenAsync(token);
        Assert.Equal("fooddeliverydb_test", await ScalarAsync<string>(connection, "SELECT current_database()", token));
        Assert.Equal(2L, await ScalarAsync<long>(connection,
            """
            SELECT count(*) FROM "__EFMigrationsHistory"
            WHERE "MigrationId" IN ('20261201182346_InitialCreate', '20261215201241_UseSnakeCase')
            """, token));
        // У начального заказа №2 две порции блюда №2. Генератор создаёт другие заказы.
        Assert.Equal(2, await ScalarAsync<int>(connection,
            "SELECT quantity FROM order_items WHERE order_id = 2 AND dish_id = 2", token));
    }

    [Fact(Skip = SkipReason, SkipUnless = nameof(DockerTestsEnabled))]
    public async Task ApiReturnsSeededCatalog()
    {
        var token = TestContext.Current.CancellationToken;
        using var health = await fixture.Api.GetAsync("/health", token);
        health.EnsureSuccessStatusCode();
        foreach (var path in new[] { "/clients", "/restaurants", "/dishes" })
        {
            using var data = JsonDocument.Parse(await fixture.Api.GetStringAsync(path, token));
            Assert.NotEmpty(data.RootElement.EnumerateArray());
        }
    }

    [Fact(Skip = SkipReason, SkipUnless = nameof(DockerTestsEnabled))]
    public async Task KafkaCatalogContainsDishesOfPublishedRestaurants()
    {
        var token = TestContext.Current.CancellationToken;
        var kafka = await fixture.App.GetConnectionStringAsync("kafka", token);
        using var catalog = await ReadCatalogAsync(kafka!, token);
        var root = catalog.RootElement;
        Assert.NotEmpty(root.GetProperty("Clients").EnumerateArray());
        var restaurants = root.GetProperty("Restaurants").EnumerateArray()
            .Select(restaurant => restaurant.GetProperty("Id").GetInt32()).ToHashSet();
        var dishes = root.GetProperty("Dishes").EnumerateArray();
        Assert.NotEmpty(dishes);
        Assert.All(dishes, dish => Assert.Contains(dish.GetProperty("RestaurantId").GetInt32(), restaurants));
    }

    // Только этот сценарий запускает генератор. Остальные не зависят от числа заказов.
    [Fact(Skip = SkipReason, SkipUnless = nameof(DockerTestsEnabled))]
    public async Task GeneratorSavesConfiguredOrdersOncePerStart()
    {
        using var timeout = CancellationTokenSource.CreateLinkedTokenSource(TestContext.Current.CancellationToken);
        timeout.CancelAfter(TimeSpan.FromMinutes(4));
        var token = timeout.Token;
        var app = fixture.App;
        await using var connection = new NpgsqlConnection(fixture.ConnectionString);
        await connection.OpenAsync(token);
        var baseline = await ScalarAsync<long>(connection, "SELECT count(*) FROM orders", token);
        var lastSeedId = await ScalarAsync<int>(connection, "SELECT coalesce(max(id), 0) FROM orders", token);
        var kafka = await app.GetConnectionStringAsync("kafka", token);
        using var catalog = await ReadCatalogAsync(kafka!, token);
        var clientIds = catalog.RootElement.GetProperty("Clients").EnumerateArray()
            .Select(client => client.GetProperty("Id").GetInt32()).ToHashSet();
        var restaurantIds = catalog.RootElement.GetProperty("Restaurants").EnumerateArray()
            .Select(restaurant => restaurant.GetProperty("Id").GetInt32()).ToHashSet();
        var dishes = catalog.RootElement.GetProperty("Dishes").EnumerateArray()
            .ToDictionary(dish => dish.GetProperty("Id").GetInt32(),
                dish => dish.GetProperty("RestaurantId").GetInt32());
        Assert.NotEmpty(clientIds);
        Assert.NotEmpty(restaurantIds);
        Assert.NotEmpty(dishes);

        var firstRun = await app.ResourceCommands.ExecuteCommandAsync(
            "generator", KnownResourceCommands.StartCommand, token);
        Assert.True(firstRun.Success, firstRun.Message);
        await app.ResourceNotifications.WaitForResourceAsync("generator", KnownResourceStates.Running, token);

        var countAfterFirstRun = baseline + AspireFixture.BatchCount * AspireFixture.BatchSize;
        await WaitForOrdersAsync(connection, countAfterFirstRun, token);

        var restart = await app.ResourceCommands.ExecuteCommandAsync(
            "generator", KnownResourceCommands.RestartCommand, token);
        Assert.True(restart.Success, restart.Message);
        var finalCount = countAfterFirstRun + AspireFixture.BatchCount * AspireFixture.BatchSize;
        await WaitForOrdersAsync(connection, finalCount, token);

        var orderIds = new HashSet<int>();
        await using (var command = new NpgsqlCommand(
            """
            SELECT o.id, o.client_id, o.restaurant_id, oi.dish_id, oi.quantity, d.restaurant_id
            FROM orders o
            LEFT JOIN order_items oi ON oi.order_id = o.id
            LEFT JOIN dishes d ON d.id = oi.dish_id
            WHERE o.id > @lastSeedId
            """, connection))
        {
            command.Parameters.AddWithValue("lastSeedId", lastSeedId);
            await using var rows = await command.ExecuteReaderAsync(token);
            while (await rows.ReadAsync(token))
            {
                orderIds.Add(rows.GetInt32(0));
                Assert.Contains(rows.GetInt32(1), clientIds);
                var restaurantId = rows.GetInt32(2);
                Assert.Contains(restaurantId, restaurantIds);
                Assert.False(rows.IsDBNull(3), "Сгенерированный заказ должен содержать блюдо");
                Assert.Equal(restaurantId, dishes[rows.GetInt32(3)]);
                Assert.Equal(1, rows.GetInt32(4));
                Assert.Equal(restaurantId, rows.GetInt32(5));
            }

            Assert.Equal(2 * AspireFixture.BatchCount * AspireFixture.BatchSize, orderIds.Count);
        }

        using var orders = JsonDocument.Parse(await fixture.Api.GetStringAsync("/orders", token));
        Assert.Equal(finalCount, orders.RootElement.GetArrayLength());
        var apiIds = orders.RootElement.EnumerateArray().Select(order => order.GetProperty("id").GetInt32());
        Assert.True(orderIds.IsSubsetOf(apiIds), "API должен вернуть все сгенерированные заказы");
    }

    private static async Task<JsonDocument> ReadCatalogAsync(string connectionString, CancellationToken token)
    {
        using var consumer = new ConsumerBuilder<Ignore, string>(new ConsumerConfig
        {
            BootstrapServers = connectionString,
            GroupId = $"integration-catalog-{Guid.NewGuid():N}",
            AutoOffsetReset = AutoOffsetReset.Earliest,
            EnableAutoCommit = false
        }).Build();

        using var timeout = CancellationTokenSource.CreateLinkedTokenSource(token);
        timeout.CancelAfter(TimeSpan.FromSeconds(30));
        try
        {
            consumer.Subscribe("generation-catalog");
            while (true)
            {
                try
                {
                    return JsonDocument.Parse(consumer.Consume(timeout.Token).Message.Value);
                }
                catch (ConsumeException exception) when (!exception.Error.IsFatal && exception.Error.Code is
                    ErrorCode.UnknownTopicOrPart or ErrorCode.Local_UnknownTopic or ErrorCode.LeaderNotAvailable or
                    ErrorCode.Local_Transport or ErrorCode.Local_AllBrokersDown or ErrorCode.Local_TimedOut)
                {
                    await Task.Delay(250, timeout.Token);
                }
            }
        }
        finally
        {
            consumer.Close();
        }
    }

    private static async Task WaitForOrdersAsync(NpgsqlConnection connection, long expected, CancellationToken token)
    {
        using var timeout = CancellationTokenSource.CreateLinkedTokenSource(token);
        timeout.CancelAfter(TimeSpan.FromSeconds(80));
        long count;
        do
        {
            await Task.Delay(250, timeout.Token);
            count = await ScalarAsync<long>(connection, "SELECT count(*) FROM orders", timeout.Token);
        } while (count < expected);

        Assert.Equal(expected, count);

        // После получения всех пакетов даём время обнаружить ошибочный повтор цикла.
        await Task.Delay(TimeSpan.FromSeconds(7), token);
        Assert.Equal(expected, await ScalarAsync<long>(connection, "SELECT count(*) FROM orders", token));
    }

    private static async Task<T> ScalarAsync<T>(NpgsqlConnection connection, string sql, CancellationToken token)
    {
        await using var command = new NpgsqlCommand(sql, connection);
        return Assert.IsType<T>(await command.ExecuteScalarAsync(token));
    }
}
