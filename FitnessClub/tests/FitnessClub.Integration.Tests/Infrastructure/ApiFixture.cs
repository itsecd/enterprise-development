using Aspire.Hosting;
using Aspire.Hosting.ApplicationModel;
using Aspire.Hosting.Testing;
using Xunit;

[assembly: AssemblyFixture(typeof(FitnessClub.Integration.Tests.Infrastructure.ApiFixture))]

namespace FitnessClub.Integration.Tests.Infrastructure;

/// <summary>
/// Запускает Aspire с временными MySQL и Kafka для интеграционных тестов
/// </summary>
public sealed class ApiFixture : IAsyncLifetime
{
    private static readonly TimeSpan _timeout = TimeSpan.FromMinutes(3);
    private DistributedApplication? _app;
    private HttpClient? _client;

    /// <summary>
    /// Клиент API, доступный после успешной инициализации фикстуры
    /// </summary>
    public HttpClient Client =>
        _client ?? throw new InvalidOperationException("Фикстура не инициализирована.");

    public async Task<string> GetKafkaConnectionAsync(CancellationToken token)
    {
        var app = _app ?? throw new InvalidOperationException("Фикстура не инициализирована.");
        await app.ResourceNotifications.WaitForResourceAsync(
            "fitnessclub-bookings-consumer", KnownResourceStates.Running, token);
        return await app.GetConnectionStringAsync("kafka", token)
            ?? throw new InvalidOperationException("Не найден адрес тестовой Kafka.");
    }

    /// <summary>
    /// Запускает приложение с изолированным хранилищем и ожидает готовности API
    /// </summary>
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

    /// <summary>
    /// Освобождает HTTP-клиент и останавливает все ресурсы Aspire
    /// </summary>
    public async ValueTask DisposeAsync()
    {
        _client?.Dispose();
        if (_app is not null)
        {
            await _app.DisposeAsync();
        }
    }
}
