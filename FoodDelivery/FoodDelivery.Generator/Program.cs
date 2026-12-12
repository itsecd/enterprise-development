using FoodDelivery.Generator.Messaging;
using FoodDelivery.Generator.Options;
using FoodDelivery.Generator.Services;

var builder = Host.CreateApplicationBuilder(args);

builder.Services.AddOptions<GeneratorOptions>()
    .BindConfiguration(GeneratorOptions.SectionName)
    .ValidateDataAnnotations()
    .ValidateOnStart();

builder.Services.AddOptions<NatsOptions>()
    .BindConfiguration(NatsOptions.SectionName)
    .ValidateDataAnnotations()
    .ValidateOnStart();

builder.AddNatsClient("nats");

builder.Services.AddSingleton<
    IOrderProducer,
    NatsOrderProducer>();

builder.Services.AddHostedService<
    OrderGeneratorService>();

var host = builder.Build();

await host.RunAsync();