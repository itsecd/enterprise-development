using AutoService.Generator;
using AutoService.Generator.Generation;
using AutoService.Generator.Messaging;
using AutoService.Generator.Options;
using AutoService.Generator.ReferenceData;
using AutoService.ServiceDefaults;

var builder = Host.CreateApplicationBuilder(args);

builder.AddServiceDefaults();

// Подключение "nats" передаёт AppHost
builder.AddNatsClient("nats");

builder.Services.AddOptions<GeneratorOptions>()
    .Bind(builder.Configuration.GetSection(GeneratorOptions.SectionName))
    .ValidateDataAnnotations()
    .ValidateOnStart();

// Aspire определяет адрес API по имени ресурса
builder.Services.AddHttpClient<ReferenceDataClient>(client => client.BaseAddress = new Uri("https+http://api"));

builder.Services.AddSingleton<OrderFaker>();
builder.Services.AddSingleton<IOrderPublisher, NatsOrderPublisher>();
builder.Services.AddHostedService<OrderGeneratorWorker>();

var host = builder.Build();
await host.RunAsync();
