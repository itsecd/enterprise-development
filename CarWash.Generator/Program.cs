using CarWash.Generator;
using CarWash.Logging;

var builder = Host.CreateApplicationBuilder(args);
builder.Services.AddLogging(RussianConsoleFormatter.Configure);

builder.Services.AddOptions<GeneratorOptions>()
    .BindConfiguration("Generator")
    .Validate(options => TimeSpan.FromSeconds(options.IntervalSeconds).TotalMilliseconds is > 0 and < uint.MaxValue,
        "Интервал генерации должен быть положительным и не превышать допустимый период таймера.")
    .Validate(options => options.BoxCount > 0, "Количество боксов должно быть положительным.")
    .ValidateOnStart();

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
