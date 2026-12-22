using Microsoft.Extensions.Configuration;

var builder = DistributedApplication.CreateBuilder(args);

var sql = builder.AddSqlServer("sql");
var nats = builder.AddNats("nats").WithJetStream();

if (builder.Configuration.GetValue("UseDataVolumes", true))
{
    sql.WithDataVolume();
    nats.WithDataVolume();
}

var database = sql.AddDatabase("salondb");

builder.AddContainer("nui", "ghcr.io/nats-nui/nui", "latest")
    .WithReference(nats)
    .WithHttpEndpoint(targetPort: 31311)
    .WaitFor(nats);

var api = builder.AddProject<Projects.BeautySalon_Api>("api")
    .WithReference(database)
    .WithReference(nats)
    .WaitFor(database)
    .WaitFor(nats)
    .WithHttpHealthCheck("/health");

var client = builder.AddProject<Projects.BeautySalon_Client>("client")
    .WithReference(api)
    .WaitFor(api);

api.WithEnvironment("ClientOrigin", client.GetEndpoint("http"));

builder.AddProject<Projects.BeautySalon_Generator>("generator")
    .WithReference(nats)
    .WaitFor(nats)
    .WaitFor(api)
    .WithEnvironment("Generator__ApiBaseUrl", api.GetEndpoint("http"));

builder.Build().Run();
