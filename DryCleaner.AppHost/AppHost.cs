var builder = DistributedApplication.CreateBuilder(args);

var postgres = builder.AddPostgres("postgres")
    .WithImageTag("18.3")
    .WithLifetime(ContainerLifetime.Persistent);

var db = postgres.AddDatabase("drycleanerdb");
var nats = builder.AddNats("nats");

var natsGenerator = builder
    .AddProject<Projects.DryCleaner_Generator_Nats>("drycleaner-generator-nats",
        launchProfileName: null)
    .WithHttpsEndpoint(name: "https")
    .WithHttpHealthCheck("/health", endpointName: "https")
    .WithReference(nats)
    .WaitFor(nats)
    .WithEnvironment("Generator__BatchSize", "5")
    .WithEnvironment("Generator__PayloadLimit", "20")
    .WithEnvironment("Generator__WaitTime", "1");

builder.AddProject<Projects.DryCleaner_Api>("drycleaner-api")
    .WithReference(db)
    .WithReference(nats)
    .WaitFor(db)
    .WaitFor(nats)
    .WaitFor(natsGenerator);

builder.Build().Run();