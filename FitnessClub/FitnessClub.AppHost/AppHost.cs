var builder = DistributedApplication.CreateBuilder(args);

var database = builder.AddPostgres("postgres")
    .WithImageTag("17-alpine")
    .WithDataVolume()
    .AddDatabase("fitnessclub");

var api = builder.AddProject<Projects.FitnessClub_Api>(
        "fitnessclub-api",
        launchProfileName: "https")
    .WithReference(database)
    .WaitFor(database)
    .WithHttpHealthCheck("/health", endpointName: "https");

builder.AddProject<Projects.FitnessClub_Generator>("fitnessclub-generator")
    .WithReference(api)
    .WithEnvironment("ApiAddress", api.GetEndpoint("https"))
    .WaitFor(api);

builder.Build().Run();
