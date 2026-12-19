using Microsoft.Extensions.Configuration;

var builder = DistributedApplication.CreateBuilder(args);

var postgres = builder.AddPostgres("postgres");
var kafka = builder.AddKafka("kafka");

if (builder.Configuration.GetValue("UseVolumes", true))
{
    postgres.WithDataVolume();
    kafka.WithDataVolume();
}

if (builder.Configuration.GetValue("UseKafkaUI", true))
{
    kafka.WithKafkaUI();
}

var salonDb = postgres.AddDatabase("salon");

var api = builder.AddProject<Projects.BeautySalon_Api>("beautysalon-api")
    .WithUrl("/scalar", "Scalar")
    .WithReference(salonDb)
    .WithReference(kafka)
    .WithEnvironment("Kafka__Enabled", "true")
    .WaitFor(salonDb)
    .WaitFor(kafka)
    .WithHttpHealthCheck("/health");

if (builder.Configuration.GetValue("StartGenerator", true))
{
    builder.AddProject<Projects.BeautySalon_Generator>("beautysalon-generator")
        .WithReference(kafka)
        .WaitFor(kafka)
        .WaitFor(api);
}

builder.Build().Run();