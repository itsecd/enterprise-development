using Microsoft.Extensions.Configuration;

var builder = DistributedApplication.CreateBuilder(args);

var isIntegrationTesting = builder.Configuration.GetValue("IntegrationTesting", false);

var mysql = builder.AddMySql("mysql");

if (!isIntegrationTesting)
{
    mysql.WithDataVolume("fitnessgym-mysql-data");
}

var fitnessGymDb = mysql.AddDatabase("fitnessgymdb");

var api = builder.AddProject<Projects.FitnessGym_Api>("fitnessgym-api")
    .WithUrl("/scalar/v1", "Scalar")
    .WithHttpHealthCheck("/health")
    .WithReference(fitnessGymDb)
    .WaitFor(fitnessGymDb);

if (!isIntegrationTesting)
{
    builder.AddProject<Projects.FitnessGym_Generator_Host>("fitnessgym-generator")
        .WithReference(api)
        .WaitFor(api);
}

builder.Build().Run();
