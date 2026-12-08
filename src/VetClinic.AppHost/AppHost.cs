var builder = DistributedApplication.CreateBuilder(args);

var postgres = builder.AddPostgres("postgres");

var database = postgres.AddDatabase("vetclinic");
var kafka = builder.AddKafka("kafka")
    .WithEndpoint("tcp", endpoint => endpoint.Port = 19092)
    .WithEndpointProxySupport(false)
    .WithEnvironment(
        "KAFKA_ADVERTISED_LISTENERS",
        "PLAINTEXT://localhost:29092,PLAINTEXT_HOST://127.0.0.1:19092,PLAINTEXT_INTERNAL://kafka:9093");

const string kafkaBootstrapServers = "127.0.0.1:19092";

builder.AddProject<Projects.VetClinic_Api>("api", "http")
    .WithReference(database)
    .WithEnvironment("KAFKA_BOOTSTRAP_SERVERS", kafkaBootstrapServers)
    .WaitFor(database)
    .WaitFor(kafka);

var generationEnabled = !bool.TryParse(
    builder.Configuration["Generation:Enabled"],
    out var configuredGenerationEnabled)
    || configuredGenerationEnabled;

if (generationEnabled)
{
    builder.AddProject<Projects.VetClinic_Generator>("generator")
        .WithEnvironment("KAFKA_BOOTSTRAP_SERVERS", kafkaBootstrapServers)
        .WaitFor(kafka);
}

builder.Build().Run();
