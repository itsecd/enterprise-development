var builder = DistributedApplication.CreateBuilder(args);

var mySql = builder.AddMySql("mysql");
var database = mySql.AddDatabase("museum");

var kafka = builder.AddKafka("kafka")
    .WithKafkaUI();

builder.AddProject<Projects.Museum_Api>("museum-api")
    .WithReference(database)
    .WaitFor(database)
    .WithReference(kafka)
    .WaitFor(kafka)
    .WithUrlForEndpoint("http", url =>
    {
        url.DisplayText = "Scalar (OpenAPI UI)";
        url.Url = "/scalar";
    });

builder.AddProject<Projects.Museum_Generator>("museum-generator")
    .WithReference(kafka)
    .WaitFor(kafka);

builder.Build().Run();
