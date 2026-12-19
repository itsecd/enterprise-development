using Aspire.Hosting;
using Aspire.Hosting.Testing;

namespace BeautySalon.IntegrationTests;

/// <summary>
/// Запускает изолированные PostgreSQL, Kafka и API без генератора и постоянных томов.
/// </summary>
public sealed class SalonAppFixture : IAsyncLifetime
{
    private DistributedApplication? _app;

    /// <summary>
    /// Клиент запущенного API.
    /// </summary>
    public HttpClient Client { get; private set; } = null!;

    /// <summary>
    /// Строка подключения к тестовому брокеру.
    /// </summary>
    public string KafkaConnectionString { get; private set; } = string.Empty;

    /// <inheritdoc />
    public async ValueTask InitializeAsync()
    {
        using var timeout = new CancellationTokenSource(TimeSpan.FromMinutes(3));
        var builder = await DistributedApplicationTestingBuilder.CreateAsync<Projects.BeautySalon_AppHost>(
            ["UseVolumes=false", "StartGenerator=false", "UseKafkaUI=false"],
            timeout.Token);
        builder.Configuration["AppHost:FilePath"] = string.Empty;
        _app = await builder.BuildAsync(timeout.Token);
        await _app.StartAsync(timeout.Token);
        await _app.ResourceNotifications.WaitForResourceHealthyAsync("beautysalon-api", timeout.Token);
        Client = _app.CreateHttpClient("beautysalon-api", "http");
        KafkaConnectionString = await _app.GetConnectionStringAsync("kafka", timeout.Token)
            ?? throw new InvalidOperationException("Aspire не передал строку подключения к Kafka.");
    }

    /// <inheritdoc />
    public async ValueTask DisposeAsync()
    {
        Client.Dispose();
        if (_app is not null)
        {
            await _app.DisposeAsync();
        }
    }
}
