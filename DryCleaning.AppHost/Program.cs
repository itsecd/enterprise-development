var builder = DistributedApplication.CreateBuilder(args);

var postgres = builder.AddPostgres("postgres")
    .WithImageTag("16")
    .WithDataVolume("drycleaning-lab3-postgres-data");
var database = postgres.AddDatabase("drycleaning");

builder.AddProject<Projects.DryCleaning_Api>("api", launchProfileName: "http")
    .WithReference(database)
    .WaitFor(database);

builder.Build().Run();
