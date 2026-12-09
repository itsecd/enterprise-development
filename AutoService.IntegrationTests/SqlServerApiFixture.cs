using Aspire.Hosting;
using Aspire.Hosting.Testing;

namespace AutoService.IntegrationTests;

/// <summary>Запускает API с отдельной базой SQL Server через Aspire.</summary>
public sealed class SqlServerApiFixture : IAsyncLifetime
{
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
            await _app.ResourceNotifications.WaitForResourceHealthyAsync("autoservice-api", cancellationToken);
            _client = _app.CreateHttpClient("autoservice-api");
        }
        catch
        {
            await _app.DisposeAsync();
            _app = null;
            throw;
        }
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
