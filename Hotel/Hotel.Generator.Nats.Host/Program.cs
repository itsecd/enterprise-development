using Hotel.Generator.Nats.Host;
using Hotel.Generator.Services;

var builder = WebApplication.CreateBuilder(args);

builder.AddServiceDefaults();

builder.AddNatsClient("nats", configureOptions: options =>
    options with { RetryOnInitialConnect = true });

builder.Services.AddHttpClient<BookingDataClient>(client =>
{
    client.BaseAddress = new Uri("https+http://hotel-api");
});

builder.Services.AddScoped<IProducerService, BookingNatsProducer>();
builder.Services.AddHostedService<GeneratorService>();

var app = builder.Build();

app.MapDefaultEndpoints();

app.Run();