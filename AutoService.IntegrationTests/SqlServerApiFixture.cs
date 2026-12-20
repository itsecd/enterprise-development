using Aspire.Hosting;
using Aspire.Hosting.ApplicationModel;
using Aspire.Hosting.Testing;
using AutoService.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace AutoService.IntegrationTests;

/// <summary>Запускает API с отдельной базой SQL Server через Aspire.</summary>
public sealed class SqlServerApiFixture : IAsyncLifetime
{
    private const string GeneratorResource = "autoservice-generator";
    private const string ApiResource = "autoservice-api";

    private DistributedApplication? _app;
    private HttpClient? _client;

    /// <summary>Клиент запущенного HTTP API.</summary>
    public HttpClient Client => _client ?? throw new InvalidOperationException("The API has not started.");

    /// <inheritdoc />
    public async ValueTask InitializeAsync()
    {
        using var timeout = CancellationTokenSource.CreateLinkedTokenSource(TestContext.Current.CancellationToken);
        timeout.CancelAfter(TimeSpan.FromMinutes(4));
        var cancellationToken = timeout.Token;

        var builder = await DistributedApplicationTestingBuilder.CreateAsync<Projects.AutoService_AppHost>(
            ["--AutoService:EphemeralDatabase=true", "--AutoService:ManualGenerator=true", "--Generator:OrderCount=3"],
            cancellationToken);

        _app = await builder.BuildAsync(cancellationToken);
        try
        {
            await _app.StartAsync(cancellationToken);
            await _app.ResourceNotifications.WaitForResourceHealthyAsync(ApiResource, cancellationToken);
            var completed = await _app.ResourceNotifications.WaitForResourceAsync(
                "autoservice-migrator", resource => resource.Snapshot.ExitCode is not null, cancellationToken);
            Assert.Equal(0, completed.Snapshot.ExitCode);
            _client = _app.CreateHttpClient(ApiResource);
        }
        catch
        {
            await _app.DisposeAsync();
            _app = null;
            throw;
        }
    }

    /// <summary>Подключается к веб-клиенту на назначенном Aspire порту после успешной проверки готовности.</summary>
    public async Task<HttpClient> CreateWebClientAsync(CancellationToken cancellationToken)
    {
        var app = _app ?? throw new InvalidOperationException("The app has not started.");
        using var timeout = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        timeout.CancelAfter(TimeSpan.FromMinutes(2));
        await app.ResourceNotifications.WaitForResourceHealthyAsync("autoservice-web", timeout.Token);

        return app.CreateHttpClient("autoservice-web", "http");
    }

    /// <summary>Открывает контекст тестовой базы независимо от процесса API.</summary>
    public async Task<AutoServiceDbContext> CreateDbContextAsync(CancellationToken cancellationToken)
    {
        var app = _app ?? throw new InvalidOperationException("The app has not started.");
        var connectionString = await app.GetConnectionStringAsync("autoservice", cancellationToken)
            ?? throw new InvalidOperationException("The SQL Server connection string is missing.");
        var options = new DbContextOptionsBuilder<AutoServiceDbContext>().UseSqlServer(connectionString).Options;

        return new(options);
    }

    /// <summary>Запускает генератор как ресурс Aspire и проверяет его завершение.</summary>
    public async Task RunGeneratorAsync(CancellationToken cancellationToken)
    {
        var app = _app ?? throw new InvalidOperationException("The app has not started.");
        using var timeout = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        timeout.CancelAfter(TimeSpan.FromMinutes(2));
        var token = timeout.Token;
        var commands = app.Services.GetRequiredService<ResourceCommandService>();

        var start = await commands.ExecuteCommandAsync(GeneratorResource, KnownResourceCommands.StartCommand, token);
        Assert.True(start.Success, start.Message);
        var completed = await app.ResourceNotifications.WaitForResourceAsync(
            GeneratorResource, resource => resource.Snapshot.ExitCode is not null, token);
        Assert.Equal(0, completed.Snapshot.ExitCode);
    }

    /// <summary>Возвращает строку подключения тестового брокера RabbitMQ.</summary>
    public async Task<string> GetRabbitConnectionStringAsync(CancellationToken cancellationToken)
    {
        var app = _app ?? throw new InvalidOperationException("The app has not started.");

        return await app.GetConnectionStringAsync("rabbitmq", cancellationToken)
            ?? throw new InvalidOperationException("The RabbitMQ connection string is missing.");
    }

    /// <summary>Перезапускает API без перезапуска базы.</summary>
    public async Task RestartApiAsync(CancellationToken cancellationToken)
    {
        var app = _app ?? throw new InvalidOperationException("The app has not started.");
        using var timeout = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        timeout.CancelAfter(TimeSpan.FromMinutes(1));
        var token = timeout.Token;
        var commands = app.Services.GetRequiredService<ResourceCommandService>();

        var stop = await commands.ExecuteCommandAsync(ApiResource, KnownResourceCommands.StopCommand, token);
        Assert.True(stop.Success, stop.Message);
        await app.ResourceNotifications.WaitForResourceAsync(ApiResource,
            [KnownResourceStates.Exited, KnownResourceStates.Finished], token);

        var start = await commands.ExecuteCommandAsync(ApiResource, KnownResourceCommands.StartCommand, token);
        Assert.True(start.Success, start.Message);
        await app.ResourceNotifications.WaitForResourceAsync(ApiResource, KnownResourceStates.Running, token);
        await app.ResourceNotifications.WaitForResourceHealthyAsync(ApiResource, token);

        _client?.Dispose();
        _client = app.CreateHttpClient(ApiResource);
    }

    /// <inheritdoc />
    public async ValueTask DisposeAsync()
    {
        _client?.Dispose();
        if (_app is not null)
        {
            await _app.DisposeAsync();
        }
    }
}
