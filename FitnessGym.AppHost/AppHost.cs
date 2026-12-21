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
    .WithReference(fitnessGymDb)
    .WaitFor(fitnessGymDb);

if (isIntegrationTesting)
{
    // В тестах сертификат разработчика не является доверенным, поэтому проверка идёт по HTTP
    api.WithHttpHealthCheck("/health", endpointName: "http");
}
else
{
    api.WithHttpHealthCheck("/health");
}

if (!isIntegrationTesting)
{
    builder.AddProject<Projects.FitnessGym_Generator_Host>("fitnessgym-generator")
        .WithReference(api)
        .WithEnvironment("Generator__ServerAddress", api.GetEndpoint("https"))
        .WaitFor(api);
}

builder.Build().Run();
