using AutoService.Persistence;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

var builder = Host.CreateApplicationBuilder(args);
builder.AddAutoServiceDatabase();

using var host = builder.Build();
var lifetime = host.Services.GetRequiredService<IHostApplicationLifetime>();

await host.StartAsync(lifetime.ApplicationStopping);
await host.MigrateAutoServiceAsync(lifetime.ApplicationStopping);

host.Services.GetRequiredService<ILoggerFactory>()
    .CreateLogger("AutoService.Migrator")
    .LogInformation("Миграции базы автосервиса применены.");

await host.StopAsync();
