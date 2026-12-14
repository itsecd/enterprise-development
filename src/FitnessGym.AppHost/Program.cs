using Microsoft.Extensions.Configuration;

var builder = DistributedApplication.CreateBuilder(args);

var password = builder.AddParameter("postgres-password", secret: true);
var postgres = builder.AddPostgres("postgres", password: password)
    .WithImageTag("18.3");

// В тестах данные живут только в контейнере и не используют рабочий том.
if (builder.Configuration.GetValue("UseVolumes", true))
{
    postgres.WithDataVolume("fitnessgym-postgres-data");
}

var database = postgres.AddDatabase("fitnessgym");

var migrations = builder.AddProject<Projects.FitnessGym_MigrationService>("migrations")
    .WithReference(database)
    .WaitFor(database);

var rabbitmq = builder.AddRabbitMQ("rabbitmq")
    .WithImageTag("4.2.0-management")
    .WithManagementPlugin();

if (builder.Configuration.GetValue("UseVolumes", true))
{
    rabbitmq.WithDataVolume();
}

var api = builder.AddProject<Projects.FitnessGym_Api>("api")
    .WithReference(database)
    .WithReference(rabbitmq)
    .WaitFor(rabbitmq)
    .WaitForCompletion(migrations)
    .WithHttpHealthCheck("/health");

builder.AddProject<Projects.FitnessGym_Generator>("generator")
    .WithReference(rabbitmq)
    .WaitFor(rabbitmq)
    .WaitFor(api);

builder.AddProject<Projects.FitnessGym_ClientHost>("client")
    .WithEnvironment("ApiEndpoint", api.GetEndpoint("http"))
    .WaitFor(api)
    .WithHttpHealthCheck("/health");

builder.Build().Run();
