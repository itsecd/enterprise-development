using Confluent.Kafka;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using VetClinic.Generator;

var builder = Host.CreateApplicationBuilder(new HostApplicationBuilderSettings
{
    Args = args,
    ContentRootPath = AppContext.BaseDirectory
});

builder.AddServiceDefaults();

var bootstrapServers = Environment.GetEnvironmentVariable("KAFKA_BOOTSTRAP_SERVERS")
    ?? builder.Configuration.GetConnectionString("kafka")
    ?? throw new InvalidOperationException("Не задан адрес подключения к Kafka.");

builder.Services.AddSingleton(new ProducerConfig
{
    BootstrapServers = bootstrapServers,
    AllowAutoCreateTopics = true,
    EnableIdempotence = true,
    MessageTimeoutMs = 5000,
    BrokerAddressFamily = BrokerAddressFamily.V4
});

builder.Services.AddOptions<GenerationOptions>()
    .Bind(builder.Configuration.GetRequiredSection("Generation"))
    .Validate(options => options.IntervalSeconds > 0, "Интервал генерации должен быть положительным.")
    .Validate(options => options.BatchSize > 0, "Размер пачки должен быть положительным.")
    .ValidateOnStart();

builder.Services.AddSingleton<AppointmentGenerator>();
builder.Services.AddHostedService<GeneratorWorker>();

await builder.Build().RunAsync();
