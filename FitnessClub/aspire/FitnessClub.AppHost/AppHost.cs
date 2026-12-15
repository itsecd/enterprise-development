using System.Reflection;
using FitnessClub.Contracts.Messaging;
using Microsoft.Extensions.Configuration;

var builder = DistributedApplication.CreateBuilder(args);

builder.Configuration.AddUserSecrets(Assembly.GetExecutingAssembly());

var ephemeral = builder.Configuration.GetValue<bool>("UseEphemeralStorage");

var mysqlPassword = builder.AddParameter("mysql-password", secret: true);
var mysql = builder.AddMySql("mysql", mysqlPassword, port: ephemeral ? null : 3306);

var db = mysql.AddDatabase("fitnessclub-db");
var kafka = builder.AddKafka("kafka").WithKafkaUI();
var kafkaTopic = builder.Configuration["Kafka:Topic"] ?? KafkaTopics.Bookings;
var kafkaGroupId = builder.Configuration["Kafka:GroupId"] ?? KafkaConsumerGroups.BookingEvents;

if (!ephemeral)
{
    kafka.WithDataVolume("fitnessclub-kafka-data");
    mysql.WithDataVolume("fitnessclub-mysql-data");
}

builder.AddProject<Projects.FitnessClub_BookingEvents_Consumer>(
        "fitnessclub-booking-events-consumer")
    .WithReference(kafka)
    .WithEnvironment("Kafka__Topic", kafkaTopic)
    .WithEnvironment("Kafka__GroupId", kafkaGroupId)
    .WaitFor(kafka);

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
    .WithEnvironment("Kafka__Topic", kafkaTopic)
    .WaitFor(db)
    .WaitFor(kafka)
    .WaitForCompletion(migrations);

if (!ephemeral && builder.Configuration.GetValue("Generator:Enabled", true))
{
    builder
        .AddProject<Projects.FitnessClub_DataGenerator>(
            "fitnessclub-data-generator")
        .WithReference(kafka)
        .WithReference(api)
        .WithEnvironment("Kafka__Topic", kafkaTopic)
        .WaitFor(kafka)
        .WaitFor(api);
}

builder.Build().Run();
