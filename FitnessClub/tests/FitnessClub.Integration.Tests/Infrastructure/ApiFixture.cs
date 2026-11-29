using Aspire.Hosting;
using Aspire.Hosting.Testing;
using Xunit;

[assembly: AssemblyFixture(typeof(FitnessClub.Integration.Tests.Infrastructure.ApiFixture))]

namespace FitnessClub.Integration.Tests.Infrastructure;

public sealed class ApiFixture : IAsyncLifetime
{
    private static readonly TimeSpan _timeout = TimeSpan.FromMinutes(3);
    private DistributedApplication? _app;
    private HttpClient? _client;
    public HttpClient Client =>
        _client ?? throw new InvalidOperationException("Фикстура не инициализирована.");

    public async ValueTask DisposeAsync()
    {
        _client?.Dispose();
        if (_app is not null)
        {
            await _app.DisposeAsync();
        }
    }

    public async ValueTask InitializeAsync()
    {
        var appHost = await DistributedApplicationTestingBuilder
            .CreateAsync<Projects.FitnessClub_AppHost>(
            [
                "Parameters:mysql-password=testpassword123",
                "UseEphemeralStorage=true"
            ]);
        
        _app = await appHost.BuildAsync().WaitAsync(_timeout);
        await _app.StartAsync().WaitAsync(_timeout);
        await _app.ResourceNotifications
            .WaitForResourceHealthyAsync("fitnessclub-api")
            .WaitAsync(_timeout);
        _client = _app.CreateHttpClient("fitnessclub-api");
    }
}