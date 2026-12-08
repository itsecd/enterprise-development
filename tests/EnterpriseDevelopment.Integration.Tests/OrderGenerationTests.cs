using System.Text.Json;
using Aspire.Hosting;
using Aspire.Hosting.ApplicationModel;
using Aspire.Hosting.Testing;
using Confluent.Kafka;
using Npgsql;

namespace EnterpriseDevelopment.Integration.Tests;

/// <summary>
/// Проверяет генерацию и сохранение заказов в изолированном приложении Aspire
/// </summary>
public class OrderGenerationTests
{
    private const string DatabaseName = "fooddeliverydb_test";
    private const int BatchCount = 3;
    private const int BatchSize = 5;

    /// <summary>
    /// Признак явного запуска тестов с Docker
    /// </summary>
    public static bool DockerTestsEnabled =>
        Environment.GetEnvironmentVariable("RUN_ASPIRE_INTEGRATION_TESTS") == "1";

    /// <summary>
    /// Проверяет публикацию каталога, запись заказов и одноразовую генерацию при каждом запуске
    /// </summary>
    [Fact(Skip = "Для запуска с Docker установите RUN_ASPIRE_INTEGRATION_TESTS=1",
        SkipUnless = nameof(DockerTestsEnabled))]
    [Trait("Category", "Integration")]
    public async Task AppHost_GeneratesAndSavesOrdersFromKafkaCatalog()
    {
        using var timeout = CancellationTokenSource.CreateLinkedTokenSource(TestContext.Current.CancellationToken);
        timeout.CancelAfter(TimeSpan.FromMinutes(4));
        var token = timeout.Token;

        await using var builder =
            await DistributedApplicationTestingBuilder.CreateAsync<Projects.EnterpriseDevelopment_AppHost>(
                ["--environment=Development", "--IntegrationTesting=true"], token);
        var postgres = builder.CreateResourceBuilder<ContainerResource>("postgres").Resource;
        var database = builder.CreateResourceBuilder<PostgresDatabaseResource>("fooddeliverydb").Resource;
        Assert.Empty(postgres.Annotations.OfType<ContainerMountAnnotation>());
        Assert.Equal(DatabaseName, database.DatabaseName);

        builder.CreateResourceBuilder<ProjectResource>("generator")
            .WithExplicitStart()
            .WithEnvironment("OrderGeneration__BatchCount", BatchCount.ToString())
            .WithEnvironment("OrderGeneration__BatchSize", BatchSize.ToString());

        await using var app = await builder.BuildAsync(token);
        try
        {
            await app.StartAsync(token);
            foreach (var resource in new[] { "postgres", "fooddeliverydb", "kafka", "api" })
            {
                await app.ResourceNotifications.WaitForResourceHealthyAsync(
                    resource, WaitBehavior.StopOnResourceUnavailable, token);
            }

            var connectionString = await app.GetConnectionStringAsync("fooddeliverydb", token);
            Assert.Equal(DatabaseName, new NpgsqlConnectionStringBuilder(connectionString!).Database);
            await using var connection = new NpgsqlConnection(connectionString);
            await connection.OpenAsync(token);
            Assert.Equal(DatabaseName, await ScalarAsync<string>(connection, "SELECT current_database()", token));
            Assert.Equal(1L, await ScalarAsync<long>(connection,
                """
                SELECT count(*) FROM "__EFMigrationsHistory"
                WHERE "MigrationId" = '20261201182346_InitialCreate'
                """, token));

            var baseline = await ScalarAsync<long>(connection, """SELECT count(*) FROM "Orders" """, token);
            var lastSeedId = await ScalarAsync<int>(connection, """SELECT coalesce(max("Id"), 0) FROM "Orders" """, token);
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

            var countAfterFirstRun = baseline + BatchCount * BatchSize;
            await WaitForOrdersAsync(connection, countAfterFirstRun, token);
            await Task.Delay(TimeSpan.FromSeconds(7), token);
            Assert.Equal(countAfterFirstRun,
                await ScalarAsync<long>(connection, """SELECT count(*) FROM "Orders" """, token));

            var restart = await app.ResourceCommands.ExecuteCommandAsync(
                "generator", KnownResourceCommands.RestartCommand, token);
            Assert.True(restart.Success, restart.Message);
            var finalCount = countAfterFirstRun + BatchCount * BatchSize;
            await WaitForOrdersAsync(connection, finalCount, token);

            await using (var command = new NpgsqlCommand(
                """
                SELECT o."Id", o."ClientId", o."RestaurantId", oi."DishId", oi."Quantity", d."RestaurantId"
                FROM "Orders" o
                LEFT JOIN "OrderItems" oi ON oi."OrderId" = o."Id"
                LEFT JOIN "Dishes" d ON d."Id" = oi."DishId"
                WHERE o."Id" > @lastSeedId
                """, connection))
            {
                command.Parameters.AddWithValue("lastSeedId", lastSeedId);
                var orderIds = new HashSet<int>();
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

                Assert.Equal(2 * BatchCount * BatchSize, orderIds.Count);
            }

            using var client = new HttpClient(new SocketsHttpHandler { UseProxy = false })
            {
                BaseAddress = app.GetEndpoint("api", "http"),
                Timeout = TimeSpan.FromSeconds(15)
            };
            foreach (var path in new[] { "/health", "/clients", "/restaurants", "/dishes" })
            {
                using var response = await client.GetAsync(path, token);
                response.EnsureSuccessStatusCode();
            }

            using var orders = JsonDocument.Parse(await client.GetStringAsync("/orders", token));
            Assert.Equal(finalCount, orders.RootElement.GetArrayLength());
        }
        finally
        {
            using var shutdown = new CancellationTokenSource(TimeSpan.FromSeconds(45));
            await app.StopAsync(shutdown.Token);
        }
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
                catch (ConsumeException exception) when (exception.Error.Code is
                    ErrorCode.UnknownTopicOrPart or ErrorCode.Local_UnknownTopic)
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
            count = await ScalarAsync<long>(connection, """SELECT count(*) FROM "Orders" """, timeout.Token);
        } while (count < expected);

        Assert.Equal(expected, count);
    }

    private static async Task<T> ScalarAsync<T>(NpgsqlConnection connection, string sql, CancellationToken token)
    {
        await using var command = new NpgsqlCommand(sql, connection);
        return Assert.IsType<T>(await command.ExecuteScalarAsync(token));
    }
}
