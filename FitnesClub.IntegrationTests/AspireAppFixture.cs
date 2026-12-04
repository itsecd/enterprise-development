using Aspire.Hosting;
using Aspire.Hosting.Testing;

namespace FitnesClub.IntegrationTests;

/// <summary>
/// Фикстура для запуска инфраструктуры .NET Aspire (MS SQL Server + API) перед интеграционными тестами.
/// </summary>
public class AspireAppFixture : IAsyncLifetime
{
    public DistributedApplication App { get; private set; } = null!;
    public HttpClient ApiClient { get; private set; } = null!;

    public async ValueTask InitializeAsync()
    {
        var appHost = await DistributedApplicationTestingBuilder
            .CreateAsync<Projects.FitnesClub_AppHost>();

        App = await appHost.BuildAsync();
        await App.StartAsync();

        using var cts = new CancellationTokenSource(TimeSpan.FromMinutes(3));
        await App.ResourceNotifications.WaitForResourceHealthyAsync("api", cts.Token);

        ApiClient = App.CreateHttpClient("api", "http");
    }

    public async ValueTask DisposeAsync()
    {
        ApiClient?.Dispose();
        if (App is not null)
        {
            await App.DisposeAsync();
        }
    }
}
