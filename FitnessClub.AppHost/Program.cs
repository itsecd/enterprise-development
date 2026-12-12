var builder = DistributedApplication.CreateBuilder(args);

var password = builder.AddParameter("postgres-password", secret: true);
var postgres = builder.AddPostgres("postgres", password: password)
    .WithDataVolume("fitnessclub-postgres-data");

var database = postgres.AddDatabase("fitnessclub");

builder.AddProject<Projects.FitnessClub_Api>("api", launchProfileName: "http")
    .WithReference(database)
    .WaitFor(database)
    .WithHttpHealthCheck("/health");

builder.Build().Run();
