using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace BeautySalon.Infrastructure.Nats;

public static class NatsAppointmentExtensions
{
    public static void AddGeneratedAppointmentConsumer(this IHostApplicationBuilder builder)
    {
        builder.AddNatsClient("nats", options => options with { RetryOnInitialConnect = true });
        builder.Services.AddHostedService<GeneratedAppointmentConsumer>();
    }
}
