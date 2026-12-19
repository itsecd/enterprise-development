using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace AutoService.Infrastructure.Nats;

/// <summary>
/// Подключение приёма заказов из NATS
/// </summary>
public static class NatsInfrastructureExtensions
{
    /// <summary>
    /// Регистрирует клиент NATS и фоновую службу, которая сохраняет заказы из брокера.
    /// Адрес брокера с указанным именем передаёт Aspire
    /// </summary>
    /// <param name="builder">Построитель приложения</param>
    /// <param name="connectionName">Имя подключения к NATS</param>
    public static IHostApplicationBuilder AddNatsOrderConsumer(this IHostApplicationBuilder builder,
        string connectionName)
    {
        builder.AddNatsClient(connectionName);

        builder.Services.AddScoped<OrderMessageHandler>();
        builder.Services.AddHostedService<NatsOrderConsumer>();

        return builder;
    }
}
