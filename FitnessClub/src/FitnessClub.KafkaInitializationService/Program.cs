using FitnessClub.Infrastructure.Kafka;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

var builder = Host.CreateApplicationBuilder(args);

builder.AddServiceDefaults();

builder.Services
    .AddKafkaConfiguration(builder.Configuration)
    .AddKafkaTopicInitializer();

using var host = builder.Build();

await host.StartAsync();

try
{
    var lifetime = host.Services.GetRequiredService<IHostApplicationLifetime>();
    var initializer = host.Services.GetRequiredService<KafkaTopicInitializer>();
    await initializer.InitializeAsync(lifetime.ApplicationStopping);
}
finally
{
    await host.StopAsync();
}