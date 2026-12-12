using CarWash.Generator;
using CarWash.Logging;

var builder = Host.CreateApplicationBuilder(args);
builder.Services.AddLogging(RussianConsoleFormatter.Configure);

var apiUrl = builder.Configuration["Generator:ApiUrl"]
    ?? throw new InvalidOperationException("Не задан адрес API автомойки.");
builder.Services.AddHttpClient<OrderGenerator>(client => client.BaseAddress = new Uri(apiUrl));
builder.AddKafkaProducer<int, string>("kafka", configureSettings: settings =>
{
    settings.Config.EnableIdempotence = true;
    settings.Config.ReconnectBackoffMs = 500;
    settings.Config.ReconnectBackoffMaxMs = 10000;
    settings.Config.MessageTimeoutMs = 30000;
});
builder.Services.AddHostedService<OrderGeneratorService>();

await builder.Build().RunAsync();
