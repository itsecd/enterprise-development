using Aspire.Hosting;
using Aspire.Hosting.Testing;

namespace FitnessGym.Tests.Integration;

/// <summary>
/// Поднимает распределённое приложение для интеграционных тестов
/// </summary>
public class AppHostFixture : IAsyncLifetime
{
    private static readonly TimeSpan StartupTimeout = TimeSpan.FromMinutes(5);

    private IDistributedApplicationTestingBuilder? _builder;

    /// <summary>
    /// Запущенное приложение
    /// </summary>
    public DistributedApplication App { get; private set; } = null!;

    /// <summary>
    /// Запускает приложение в тестовом режиме без постоянного тома
    /// </summary>
    public async ValueTask InitializeAsync()
    {
        using var timeout = new CancellationTokenSource(StartupTimeout);

        _builder = await DistributedApplicationTestingBuilder
            .CreateAsync<Projects.FitnessGym_AppHost>(
                ["--IntegrationTesting=true"],
                timeout.Token);

        App = await _builder.BuildAsync(timeout.Token);
        await App.StartAsync(timeout.Token);

        await App.ResourceNotifications.WaitForResourceHealthyAsync("fitnessgym-api", timeout.Token);
    }

    /// <summary>
    /// Останавливает приложение
    /// </summary>
    public async ValueTask DisposeAsync()
    {
        if (App is not null)
        {
            await App.DisposeAsync();
        }

        if (_builder is not null)
        {
            await _builder.DisposeAsync();
        }

        GC.SuppressFinalize(this);
    }
}
