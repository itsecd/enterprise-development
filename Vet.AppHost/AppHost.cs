var builder = DistributedApplication.CreateBuilder(args);

var mysql = builder.AddMySql("mysql")
    .WithImageTag("8.0.36")
    .WithDataVolume()
    .WithPhpMyAdmin();

var vetDb = mysql.AddDatabase("vetdb");

var kafka = builder.AddKafka("kafka")
    .WithKafkaUI();

var api = builder.AddProject<Projects.Vet_Api>("vet-api", launchProfileName: "https")
    .WithReference(vetDb)
    .WithReference(kafka)
    .WithEnvironment("Kafka__Enabled", "true")
    .WithEnvironment("Kafka__Topic", "vet.appointments")
    .WithEnvironment("Kafka__ConsumerGroup", "vet-api")
    .WithEnvironment("Kafka__DltTopic", "vet.appointments-dlt")
    .WaitFor(kafka)
    .WaitFor(vetDb)
    .WithHttpHealthCheck("/health", endpointName: "https");

var client = builder.AddProject<Projects.Vet_Client>("vet-client", launchProfileName: "https")
    .WithEndpoint("https", endpoint =>
    {
        endpoint.IsProxied = false;
        endpoint.TargetPort = endpoint.Port;
    })
    .WithReference(api)
    .WaitFor(api)
    .WithExternalHttpEndpoints();

api.WithEnvironment("Client__Origin", client.GetEndpoint("https"));

builder.AddProject<Projects.Vet_Generator_Kafka>("vet-generator-kafka")
    .WithReference(kafka)
    .WithEnvironment("Kafka__Topic", "vet.appointments")
    .WithEnvironment("Kafka__DltTopic", "vet.appointments-dlt")
    .WithEnvironment("Generator__IntervalSeconds", "2")
    .WaitFor(kafka);

builder.Build().Run();
