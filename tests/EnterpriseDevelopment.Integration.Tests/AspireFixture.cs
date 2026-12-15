using Aspire.Hosting;
using Aspire.Hosting.ApplicationModel;
using Aspire.Hosting.Testing;
using Npgsql;

namespace EnterpriseDevelopment.Integration.Tests;

/// <summary>
/// Запускает один изолированный AppHost на класс тестов.
/// </summary>
public sealed class AspireFixture : IAsyncLifetime
{
    private const string DatabaseName = "fooddeliverydb_test";
    public const int BatchCount = 3;
    public const int BatchSize = 5;
    private IDistributedApplicationTestingBuilder? _builder;

    public static bool Enabled =>
        Environment.GetEnvironmentVariable("RUN_ASPIRE_INTEGRATION_TESTS") == "1";

    public DistributedApplication App { get; private set; } = null!;
    public string ConnectionString { get; private set; } = null!;
    public HttpClient Api { get; private set; } = null!;

    public async ValueTask InitializeAsync()
    {
        if (!Enabled)
        {
            return;
        }

        using var timeout = CancellationTokenSource.CreateLinkedTokenSource(TestContext.Current.CancellationToken);
        timeout.CancelAfter(TimeSpan.FromMinutes(3));
        var token = timeout.Token;

        _builder = await DistributedApplicationTestingBuilder.CreateAsync<Projects.EnterpriseDevelopment_AppHost>(
            ["--environment=Development", "--IntegrationTesting=true"], token);
        var postgres = _builder.CreateResourceBuilder<ContainerResource>("postgres").Resource;
        var database = _builder.CreateResourceBuilder<PostgresDatabaseResource>("fooddeliverydb").Resource;
        Assert.Empty(postgres.Annotations.OfType<ContainerMountAnnotation>());
        Assert.Equal(DatabaseName, database.DatabaseName);

        _builder.CreateResourceBuilder<ProjectResource>("generator")
            .WithExplicitStart()
            .WithEnvironment("OrderGeneration__BatchCount", BatchCount.ToString())
            .WithEnvironment("OrderGeneration__BatchSize", BatchSize.ToString());

        App = await _builder.BuildAsync(token);
        await App.StartAsync(token);
        foreach (var resource in new[] { "postgres", "fooddeliverydb", "kafka", "api" })
        {
            await App.ResourceNotifications.WaitForResourceHealthyAsync(
                resource, WaitBehavior.StopOnResourceUnavailable, token);
        }

        ConnectionString = await App.GetConnectionStringAsync("fooddeliverydb", token)
            ?? throw new InvalidOperationException("Не задана строка подключения к тестовой БД");
        Assert.Equal(DatabaseName, new NpgsqlConnectionStringBuilder(ConnectionString).Database);

        var apiEndpoint = App.GetEndpoint("api", "http");
        Api = new HttpClient(new SocketsHttpHandler { UseProxy = false })
        {
            BaseAddress = apiEndpoint,
            Timeout = TimeSpan.FromSeconds(15)
        };
    }

    public async ValueTask DisposeAsync()
    {
        // Даже при ошибке StopAsync сначала освобождается приложение, затем builder.
        await using var builder = _builder;
        await using var app = App;
        Api?.Dispose();
        if (app is not null)
        {
            using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(45));
            await app.StopAsync(timeout.Token);
        }
    }
}
