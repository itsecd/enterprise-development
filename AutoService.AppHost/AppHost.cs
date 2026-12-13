using Microsoft.Extensions.Configuration;

var builder = DistributedApplication.CreateBuilder(args);

var sqlServer = builder.AddSqlServer("sql")
    .WithImageTag("2022-latest");

if (!builder.Configuration.GetValue<bool>("AutoService:EphemeralDatabase"))
{
    sqlServer.WithDataVolume();
}

var database = sqlServer.AddDatabase("autoservice");

builder.AddProject<Projects.AutoService_Host>("autoservice-api")
    .WithReference(database)
    .WaitFor(database)
    .WithHttpHealthCheck("/health");

await builder.Build().RunAsync();
