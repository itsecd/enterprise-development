using Confluent.Kafka;
using Museum.Generator;

var builder = Host.CreateApplicationBuilder(args);


builder.Services.Configure<GeneratorOptions>(
    builder.Configuration.GetSection("Generator"));
builder.Services.AddSingleton<TicketContractGenerator>();

builder.Services.AddSingleton<IProducer<string, string>>(_ =>
{
    var bootstrapServers = builder.Configuration.GetConnectionString("kafka")
        ?? throw new InvalidOperationException("Не задана строка подключения Kafka.");

    var config = new ProducerConfig
    {
        BootstrapServers = bootstrapServers,
        EnableIdempotence = true
    };

    return new ProducerBuilder<string, string>(config).Build();
});

builder.Services.AddHostedService<Worker>();

builder.Build().Run();
