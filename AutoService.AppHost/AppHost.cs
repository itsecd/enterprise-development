using Microsoft.Extensions.Configuration;

var builder = DistributedApplication.CreateBuilder(args);

var sqlServer = builder.AddSqlServer("sql")
    .WithImageTag("2022-latest");

if (!builder.Configuration.GetValue<bool>("AutoService:EphemeralDatabase"))
{
    sqlServer.WithDataVolume();
}

var database = sqlServer.AddDatabase("autoservice");

var migrator = builder.AddProject<Projects.AutoService_Migrator>("autoservice-migrator")
    .WithReference(database)
    .WaitFor(database);

builder.AddProject<Projects.AutoService_Host>("autoservice-api")
    .WithReference(database)
    .WaitForCompletion(migrator)
    .WithHttpHealthCheck("/health");

await builder.Build().RunAsync();
