using System.Diagnostics;
using DryCleaner.Generator.Nats;

var builder = WebApplication.CreateBuilder(args);

builder.AddServiceDefaults();
builder.AddNatsClient("nats", options => options with
{
    RetryOnInitialConnect = true,
    MaxReconnectRetry = -1,
    ReconnectWaitMin = TimeSpan.FromSeconds(1),
    ReconnectWaitMax = TimeSpan.FromSeconds(10)
});
builder.Services.AddSingleton(sp =>
    new ActivitySource(sp.GetRequiredService<IHostEnvironment>().ApplicationName));
builder.Services.AddHostedService<OrderGenerationWorker>();

var app = builder.Build();

app.MapHealthChecks("/health");

app.Run();