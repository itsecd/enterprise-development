var builder = DistributedApplication.CreateBuilder(args);

// PostgreSQL
var postgres = builder.AddPostgres("postgres")
    .WithDataVolume("fooddeliverydb-lab4-data");

// База данных службы доставки еды
var database = postgres.AddDatabase(
    "fooddeliverydb",
    databaseName: "fooddeliverydb_lab4");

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
