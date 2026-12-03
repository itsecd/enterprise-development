using System.Reflection;
using Microsoft.Extensions.Configuration;

var builder = DistributedApplication.CreateBuilder(args);

builder.Configuration.AddUserSecrets(Assembly.GetExecutingAssembly());

var ephemeral = builder.Configuration.GetValue<bool>("UseEphemeralStorage");

var mysqlPassword = builder.AddParameter("mysql-password", secret: true);
var mysql = builder.AddMySql("mysql", mysqlPassword, port: ephemeral ? null : 3306);
if (!ephemeral)
    mysql.WithDataVolume("fitnessclub-mysql-data");
var db = mysql.AddDatabase("fitnessclub-db");

var migrations = builder
    .AddProject<Projects.FitnessClub_MigrationService>("fitnessclub-migrations")
    .WithReference(db)
    .WaitFor(db);

builder.AddProject<Projects.FitnessClub_Api>("fitnessclub-api")
    .WithEnvironment("ASPNETCORE_ENVIRONMENT", "Development") // це шоб все здорово было
    .WithHttpEndpoint(name: "http")
    .WithUrl("/scalar/v1", "Scalar")
    .WithHttpHealthCheck("/health")
    .WithReference(db)
    .WaitFor(db)
    .WaitForCompletion(migrations);

builder.Build().Run();