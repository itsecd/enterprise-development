using Microsoft.Extensions.Configuration;

var builder = DistributedApplication.CreateBuilder(args);
var persistData = !builder.Configuration.GetValue<bool>("AutoService:EphemeralDatabase");

var sqlServer = builder.AddSqlServer("sql")
    .WithImageTag("2022-latest");

if (persistData)
{
    sqlServer.WithDataVolume();
}

var database = sqlServer.AddDatabase("autoservice");
var rabbit = builder.AddRabbitMQ("rabbitmq").WithManagementPlugin();
if (persistData)
{
    rabbit.WithDataVolume();
}

var migrator = builder.AddProject<Projects.AutoService_Migrator>("autoservice-migrator")
    .WithReference(database)
    .WaitFor(database);

var api = builder.AddProject<Projects.AutoService_Host>("autoservice-api")
    .WithReference(database)
    .WithReference(rabbit)
    .WaitFor(rabbit)
    .WaitForCompletion(migrator)
    .WithHttpHealthCheck("/health");

var generator = builder.AddProject<Projects.AutoService_Generator>("autoservice-generator")
    .WithReference(rabbit)
    .WithEnvironment("Generator__ApiUrl", api.GetEndpoint("http"))
    .WaitFor(api);

if (builder.Configuration["Generator:OrderCount"] is { } orderCount)
{
    generator.WithEnvironment("Generator__OrderCount", orderCount);
}

if (builder.Configuration.GetValue<bool>("AutoService:ManualGenerator"))
{
    generator.WithExplicitStart();
}

builder.AddProject<Projects.AutoService_Web>("autoservice-web", options => options.ExcludeLaunchProfile = true)
    .WithHttpEndpoint(name: "http")
    .WithEnvironment("ASPNETCORE_ENVIRONMENT", builder.Environment.EnvironmentName)
    .WithEnvironment("Api__BaseAddress", api.GetEndpoint("http"))
    .WaitFor(api)
    .WithHttpHealthCheck("/health", endpointName: "http");

await builder.Build().RunAsync();
