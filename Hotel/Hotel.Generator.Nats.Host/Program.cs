using Hotel.Generator.Nats.Host;

var builder = WebApplication.CreateBuilder(args);

builder.AddServiceDefaults();

builder.AddNatsClient("nats", configureOptions: options =>
    options with { RetryOnInitialConnect = true });

builder.Services.AddScoped<IProducerService, BookingNatsProducer>();
builder.Services.AddHostedService<GeneratorService>();

var app = builder.Build();

app.MapDefaultEndpoints();

app.Run();