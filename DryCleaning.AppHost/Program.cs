var builder = DistributedApplication.CreateBuilder(args);

var postgres = builder.AddPostgres("postgres")
    .WithImageTag("16")
    .WithDataVolume("drycleaning-lab3-postgres-data");
var database = postgres.AddDatabase("drycleaning");

var kafka = builder.AddKafka("kafka").WithDataVolume();

var api = builder.AddProject<Projects.DryCleaning_Api>("api", launchProfileName: "http")
    .WithReference(database)
    .WithReference(kafka)
    .WaitFor(database)
    .WaitFor(kafka);

builder.AddProject<Projects.DryCleaning_Generator>("generator")
    .WithReference(kafka)
    .WaitFor(kafka)
    .WaitFor(api);

builder.Build().Run();
