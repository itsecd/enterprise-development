using System.Reflection;
using FitnessClub.Contracts.Messaging;
using Microsoft.Extensions.Configuration;

var builder = DistributedApplication.CreateBuilder(args);

builder.Configuration.AddUserSecrets(Assembly.GetExecutingAssembly());

var ephemeral = builder.Configuration.GetValue<bool>("UseEphemeralStorage");

var mysqlPassword = builder.AddParameter("mysql-password", secret: true);
var mysql = builder.AddMySql("mysql", mysqlPassword, port: ephemeral ? null : 3306);
if (!ephemeral)
    mysql.WithDataVolume("fitnessclub-mysql-data");
var db = mysql.AddDatabase("fitnessclub-db");
var kafka = builder.AddKafka("kafka").WithKafkaUI();
var kafkaTopic = builder.Configuration["Kafka:Topic"] ?? KafkaTopics.Bookings;
var kafkaGroupId = builder.Configuration["Kafka:GroupId"] ?? KafkaConsumerGroups.BookingEvents;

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

builder.AddProject<Projects.FitnessClub_Api>("fitnessclub-api")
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

builder.Build().Run();
