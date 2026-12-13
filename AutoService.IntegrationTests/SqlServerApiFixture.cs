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
            ["--AutoService:EphemeralDatabase=true"], cancellationToken);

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

    /// <summary>Открывает контекст тестовой базы независимо от процесса API.</summary>
    public async Task<AutoServiceDbContext> CreateDbContextAsync(CancellationToken cancellationToken)
    {
        var app = _app ?? throw new InvalidOperationException("The app has not started.");
        var connectionString = await app.GetConnectionStringAsync("autoservice", cancellationToken)
            ?? throw new InvalidOperationException("The SQL Server connection string is missing.");
        var options = new DbContextOptionsBuilder<AutoServiceDbContext>().UseSqlServer(connectionString).Options;

        return new(options);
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
