using DryCleaner.Generator.Nats.Presentation;

var builder = WebApplication.CreateBuilder(args);

builder.AddNatsClient("nats", options => options with
{
    RetryOnInitialConnect = true,
    MaxReconnectRetry = -1,
    ReconnectWaitMin = TimeSpan.FromSeconds(1),
    ReconnectWaitMax = TimeSpan.FromSeconds(10)
});
builder.Services.AddHostedService<DryCleanerNatsServer>();
builder.Services.AddHealthChecks();

var app = builder.Build();

app.MapHealthChecks("/health");

app.Run();