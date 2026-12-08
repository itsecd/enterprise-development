using Aspire.Hosting;
using Aspire.Hosting.ApplicationModel;
using Aspire.Hosting.Testing;

namespace VetClinic.Tests;

public sealed class VetClinicAppFixture : IAsyncLifetime
{
    private static readonly TimeSpan _startupTimeout = TimeSpan.FromMinutes(5);

    private DistributedApplication? _app;

    public HttpClient Client { get; private set; } = null!;

    public async ValueTask InitializeAsync()
    {
        using var timeout = new CancellationTokenSource(_startupTimeout);

        // Интеграционные тесты API проверяют seed, а не работу генератора.
        Environment.SetEnvironmentVariable("Generation__Enabled", "false");

        var appHost = await DistributedApplicationTestingBuilder
            .CreateAsync<Projects.VetClinic_AppHost>(timeout.Token);
        _app = await appHost.BuildAsync(timeout.Token);
        await _app.StartAsync(timeout.Token);

        Client = _app.CreateHttpClient("api");
        await _app.ResourceNotifications.WaitForResourceHealthyAsync("api", timeout.Token);
    }

    public async ValueTask DisposeAsync()
    {
        Client?.Dispose();

        if (_app is not null)
        {
            await _app.DisposeAsync();
        }
    }
}
