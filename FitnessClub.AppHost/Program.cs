var builder = DistributedApplication.CreateBuilder(args);

var password = builder.AddParameter("postgres-password", secret: true);
var postgres = builder.AddPostgres("postgres", password: password)
    .WithDataVolume("fitnessclub-postgres-data");

var database = postgres.AddDatabase("fitnessclub");
var kafka = builder.AddKafka("kafka")
    .WithDataVolume("fitnessclub-kafka-data")
    .WithKafkaUI(containerName: "kafbat");

builder.AddProject<Projects.FitnessClub_Api>("api", launchProfileName: "http")
    .WithReference(database)
    .WithReference(kafka)
    .WaitFor(database)
    .WaitFor(kafka)
    .WithHttpHealthCheck("/health");

builder.AddProject<Projects.FitnessClub_Generator>("generator")
    .WithReference(kafka)
    .WaitFor(kafka);

builder.Build().Run();
