using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using OpenTelemetry;
using OpenTelemetry.Metrics;
using OpenTelemetry.Trace;

namespace FitnessClub.ServiceDefaults;

/// <summary>
/// Общие настройки телеметрии сервисов фитнес-клуба.
/// </summary>
public static class Extensions
{
    /// <summary>
    /// Настроить отправку журналов, метрик и трассировок в Aspire.
    /// </summary>
    /// <typeparam name="TBuilder">Тип построителя приложения.</typeparam>
    /// <param name="builder">Построитель приложения.</param>
    /// <returns>Построитель приложения с настройками телеметрии.</returns>
    public static TBuilder AddServiceDefaults<TBuilder>(this TBuilder builder) where TBuilder : IHostApplicationBuilder
    {
        if (!string.IsNullOrWhiteSpace(builder.Configuration["OTEL_EXPORTER_OTLP_ENDPOINT"]))
        {
            builder.Services.AddOpenTelemetry()
                .WithMetrics(metrics => metrics.AddMeter("System.Runtime", "Microsoft.AspNetCore.Hosting"))
                .WithTracing(tracing => tracing.AddSource(builder.Environment.ApplicationName, "Microsoft.AspNetCore"))
                .UseOtlpExporter();
        }

        return builder;
    }
}
