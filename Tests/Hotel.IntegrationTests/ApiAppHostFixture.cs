using Aspire.Hosting;

/// <summary>
/// Фикстура приложения без включения генератора для теста Api
/// </summary>
public sealed class ApiAppHostFixture : IAsyncLifetime
{
    public DistributedApplication App { get; private set; } = null!;

    public async ValueTask InitializeAsync()
    {
        var appHost = await DistributedApplicationTestingBuilder.CreateAsync<Projects.Hotel_AppHost>(
            new[] { "App:StartGenerator=false" }
        );

        App = await appHost.BuildAsync();
        await App.StartAsync();
    }

    public async ValueTask DisposeAsync()
    {
        if (App != null)
        {
            await App.DisposeAsync();
        }
    }
}