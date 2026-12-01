using FitnessGym.Contracts.Generation;
using FitnessGym.Generator;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

var builder = Host.CreateApplicationBuilder(args);
builder.Services.AddOptions<GeneratorOptions>()
    .BindConfiguration("Generator").ValidateDataAnnotations().ValidateOnStart();
builder.Services.AddSingleton(provider => new ClubDataGenerator(
    provider.GetRequiredService<IOptions<GeneratorOptions>>().Value.Seed));
builder.Services.AddSingleton(provider => new RabbitMqBatchPublisher(
    builder.Configuration.GetConnectionString("rabbitmq")
        ?? throw new InvalidOperationException("Не задана строка подключения ConnectionStrings:rabbitmq."),
    builder.Configuration["RabbitMq:QueueName"] ?? GenerationProtocol.DefaultQueueName,
    provider.GetRequiredService<ILogger<RabbitMqBatchPublisher>>()));
builder.Services.AddHostedService<GeneratorWorker>();

await builder.Build().RunAsync();
