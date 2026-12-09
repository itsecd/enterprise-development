using Aspire.Hosting;

/// <summary>
/// Фикстура приложения с генератором для теста
/// </summary>
public sealed class GeneratorAppHostFixture : IAsyncLifetime
{
    public DistributedApplication App { get; private set; }

    public async ValueTask InitializeAsync()
    {
        var appHost = await DistributedApplicationTestingBuilder.CreateAsync<Projects.Hotel_AppHost>();
        App = await appHost.BuildAsync();
        await App.StartAsync();
    }

    public async ValueTask DisposeAsync() => await App.DisposeAsync();
}