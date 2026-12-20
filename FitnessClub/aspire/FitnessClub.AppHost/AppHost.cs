using System.Reflection;
using Confluent.Kafka;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Diagnostics.HealthChecks;

var builder = DistributedApplication.CreateBuilder(args);

builder.Configuration.AddUserSecrets(Assembly.GetExecutingAssembly());

var ephemeral = builder.Configuration.GetValue<bool>("UseEphemeralStorage");

var mysqlPassword = builder.AddParameter("mysql-password", secret: true);
var mysql = builder.AddMySql("mysql", mysqlPassword, port: ephemeral ? null : 3306);

var db = mysql.AddDatabase("fitnessclub-db");
var kafka = builder.AddKafka("kafka")
    .WithEnvironment("KAFKA_AUTO_CREATE_TOPICS_ENABLE", "false")
    .WithKafkaUI();

var kafkaCheck = kafka.Resource.Annotations.OfType<HealthCheckAnnotation>().Single();
builder.Services.Configure<HealthCheckServiceOptions>(options =>
{
    var check = options.Registrations.Single(r => r.Name == kafkaCheck.Key);
    options.Registrations.Remove(check);
});
builder.Services.AddHealthChecks().AddAsyncCheck(kafkaCheck.Key, async token =>
{
    var address = await kafka.Resource.ConnectionStringExpression.GetValueAsync(token);
    using var admin = new AdminClientBuilder(new AdminClientConfig { BootstrapServers = address }).Build();
    return admin.GetMetadata(TimeSpan.FromSeconds(3)).Brokers.Count > 0
        ? HealthCheckResult.Healthy()
        : HealthCheckResult.Unhealthy("Нет доступных брокеров Kafka.");
});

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
    .WithEnvironment("Aspire__Confluent__Kafka__Producer__DisableHealthChecks", "true")
    .WaitForCompletion(migrations);

ConfigureKafka(api);

var consumer = builder.AddProject<Projects.FitnessClub_EntityEvents_Consumer>(
        "fitnessclub-bookings-consumer")
    .WithReference(kafka)
    .WithReference(api)
    .WaitFor(api)
    .WaitForCompletion(kafkaInitialization);

ConfigureKafka(consumer);

if (!ephemeral && builder.Configuration.GetValue("Generator:Enabled", true))
{
    var generator = builder.AddProject<Projects.FitnessClub_DataGenerator>(
            "fitnessclub-data-generator")
        .WithReference(kafka)
        .WithReference(api)
        .WaitForCompletion(kafkaInitialization)
        .WaitFor(api);

    ConfigureKafka(generator);
}

builder.Build().Run();

void ConfigureKafka(IResourceBuilder<ProjectResource> resource)
{
    foreach (var setting in builder.Configuration.GetSection("Kafka").AsEnumerable())
    {
        if (setting.Value is not null)
            resource.WithEnvironment(setting.Key.Replace(":", "__"), setting.Value);
    }
}
