using CarWash.Logging;
using Microsoft.Extensions.DependencyInjection;

var builder = DistributedApplication.CreateBuilder(args);
builder.Services.AddLogging(RussianConsoleFormatter.Configure);

var database = builder.AddPostgres("postgres")
    .WithImageTag("17")
    .WithDataVolume()
    .AddDatabase("carwash");

var kafka = builder.AddKafka("kafka").WithKafkaUI();
const string topic = "carwash-orders";

var api = builder.AddProject<Projects.CarWash_Api>("carwash-api")
    .WithReference(database)
    .WithReference(kafka)
    .WithEnvironment("Kafka__Topic", topic)
    .WaitFor(database)
    .WaitFor(kafka);

builder.AddProject<Projects.CarWash_Generator>("carwash-generator")
    .WithReference(kafka)
    .WithEnvironment("Kafka__Topic", topic)
    .WithEnvironment("Generator__ApiUrl", api.GetEndpoint("http"))
    .WaitFor(kafka)
    .WaitFor(api);

builder.Build().Run();
