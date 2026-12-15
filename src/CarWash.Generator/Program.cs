using CarWash.Contracts.Messaging;
using CarWash.Generator;
using Microsoft.Extensions.Options;


Console.OutputEncoding = System.Text.Encoding.UTF8;

var builder = Host.CreateApplicationBuilder(args);

builder.AddServiceDefaults();

// Подключение к NATS: строку подключения передаёт оркестратор Aspire
builder.AddNatsClient(OrderMessaging.NatsResourceName);

builder.Services.Configure<GeneratorOptions>(builder.Configuration.GetSection(GeneratorOptions.SectionName));
builder.Services.AddSingleton(serviceProvider =>
    new OrderContractGenerator(serviceProvider.GetRequiredService<IOptions<GeneratorOptions>>().Value));
builder.Services.AddHostedService<OrderGeneratorWorker>();

await builder.Build().RunAsync();
