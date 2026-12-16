using System.Reflection;
using Microsoft.Extensions.Configuration;

var builder = DistributedApplication.CreateBuilder(args);

builder.Configuration.AddUserSecrets(Assembly.GetExecutingAssembly());

var ephemeral = builder.Configuration.GetValue<bool>("UseEphemeralStorage");

var mysqlPassword = builder.AddParameter("mysql-password", secret: true);
var mysql = builder.AddMySql("mysql", mysqlPassword, port: ephemeral ? null : 3306);

var db = mysql.AddDatabase("fitnessclub-db");
var kafka = builder.AddKafka("kafka").WithKafkaUI();

if (!ephemeral)
{
    kafka.WithDataVolume("fitnessclub-kafka-data");
    mysql.WithDataVolume("fitnessclub-mysql-data");
}

var kafkaInitialization = builder
    .AddProject<Projects.FitnessClub_KafkaInitializationService>(
        "fitnessclub-kafka-initialization")
    .WithReference(kafka)
    .WaitFor(kafka);

ConfigureKafka(kafkaInitialization);

var consumer = builder.AddProject<Projects.FitnessClub_EntityEvents_Consumer>(
        "fitnessclub-entity-events-consumer")
    .WithReference(kafka)
    .WaitFor(kafka)
    .WaitForCompletion(kafkaInitialization);

ConfigureKafka(consumer);

var migrations = builder
    .AddProject<Projects.FitnessClub_MigrationService>("fitnessclub-migrations")
    .WithReference(db)
    .WaitFor(db);

var api = builder.AddProject<Projects.FitnessClub_Api>("fitnessclub-api")
    .WithEnvironment("ASPNETCORE_ENVIRONMENT", "Development")
    .WithHttpEndpoint(name: "http")
    .WithUrl("/scalar/v1", "Scalar")
    .WithHttpHealthCheck("/health")
    .WithReference(db)
    .WithReference(kafka)
    .WaitFor(db)
    .WaitFor(kafka)
    .WaitForCompletion(kafkaInitialization)
    .WaitForCompletion(migrations);

ConfigureKafka(api);

if (!ephemeral && builder.Configuration.GetValue("Generator:Enabled", true))
{
    var generator = builder.AddProject<Projects.FitnessClub_DataGenerator>(
            "fitnessclub-data-generator")
        .WithReference(kafka)
        .WithReference(api)
        .WaitFor(kafka)
        .WaitFor(api);
        
    ConfigureKafka(generator);
}

builder.Build().Run();

void ConfigureKafka(IResourceBuilder<ProjectResource> resource)
{
    string[] sections =
    [
        "Kafka",
        "Aspire:Confluent:Kafka"
    ];

    foreach (var section in sections)
    {
        foreach (var setting in builder.Configuration
            .GetSection(section)
            .AsEnumerable())
        {
            if (setting.Value is not null)
            {
                resource.WithEnvironment(
                    setting.Key.Replace(":", "__"),
                    setting.Value);
            }
        }
    }
}