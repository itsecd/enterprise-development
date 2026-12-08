using Microsoft.Extensions.Configuration;

var builder = DistributedApplication.CreateBuilder(args);
var integrationTesting = builder.Configuration.GetValue<bool>("IntegrationTesting");

// PostgreSQL
var postgres = builder.AddPostgres("postgres");
if (integrationTesting)
{
    postgres.WithContainerRuntimeArgs("--tmpfs", "/var/lib/postgresql");
}
else
{
    postgres.WithDataVolume("fooddeliverydb-lab4-data");
}

// База данных службы доставки еды
var database = postgres.AddDatabase(
    "fooddeliverydb",
    databaseName: integrationTesting ? "fooddeliverydb_test" : "fooddeliverydb_lab4");

var kafka = builder.AddKafka("kafka");

// API применяет миграции перед запуском фоновых служб Kafka.
var api = builder.AddProject<Projects.EnterpriseDevelopment_Api>("api", launchProfileName: "http")
    .WithReference(database)
    .WithReference(kafka)
    .WithEnvironment("Kafka__Enabled", "true")
    .WithHttpHealthCheck("/health")
    .WaitFor(database)
    .WaitFor(kafka);

builder.AddProject<Projects.EnterpriseDevelopment_Generator>("generator")
    .WithReference(kafka)
    .WaitFor(kafka)
    .WaitFor(api);

builder.Build().Run();
