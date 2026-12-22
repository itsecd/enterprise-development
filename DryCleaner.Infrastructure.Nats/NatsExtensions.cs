using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace DryCleaner.Infrastructure.Nats;

/// <summary>
/// Регистрация импорта заказов из NATS.
/// </summary>
public static class NatsExtensions
{
    /// <summary>
    /// Подключает фоновый импорт, если задана строка подключения к брокеру.
    /// </summary>
    public static void AddOrderImport(this IHostApplicationBuilder builder)
    {
        if (string.IsNullOrWhiteSpace(builder.Configuration.GetConnectionString("nats")))
        {
            return;
        }

        builder.AddNatsClient("nats", options => options with
        {
            RetryOnInitialConnect = true,
            MaxReconnectRetry = -1,
            ReconnectWaitMin = TimeSpan.FromSeconds(1),
            ReconnectWaitMax = TimeSpan.FromSeconds(10)
        });
        builder.Services.AddHostedService<OrderImportWorker>();
    }
}
