using Confluent.Kafka;
using FitnessClub.Generator;
using FitnessClub.ServiceDefaults;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

var builder = Host.CreateApplicationBuilder(args);
builder.AddServiceDefaults();

var kafka = builder.Configuration.GetConnectionString("kafka");
if (string.IsNullOrWhiteSpace(kafka))
{
    throw new InvalidOperationException("Укажите строку подключения к Kafka.");
}

builder.Services.AddSingleton<IProducer<string, string>>(_ =>
    new ProducerBuilder<string, string>(new ProducerConfig
    {
        BootstrapServers = kafka,
        EnableIdempotence = true,
        MessageTimeoutMs = 0,
        ReconnectBackoffMs = 1000,
        ReconnectBackoffMaxMs = 10000
    }).Build());
builder.Services.AddHostedService<TrainingSessionProducer>();

await builder.Build().RunAsync();
