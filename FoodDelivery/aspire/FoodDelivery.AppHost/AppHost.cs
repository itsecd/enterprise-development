var builder = DistributedApplication.CreateBuilder(args);

var mysql = builder.AddMySql("mysql")
    .WithDataVolume();
var database = mysql.AddDatabase("fooddelivery");

const string ordersTopic = "food-delivery-orders";
var kafka = builder.AddKafka("kafka")
    .WithKafkaUI();

var api = builder.AddProject<Projects.FoodDelivery_Api>("food-delivery-api")
    .WithEnvironment("Kafka__TopicName", ordersTopic)
    .WithEnvironment("Kafka__ConsumerGroup", "food-delivery")
    .WithReference(database)
    .WithReference(kafka)
    .WaitFor(database)
    .WaitFor(kafka)
    .WithHttpHealthCheck("/health");

builder.AddProject<Projects.FoodDelivery_Generator_Kafka>("food-delivery-generator")
    .WithEnvironment("Kafka__TopicName", ordersTopic)
    .WithReference(kafka)
    .WaitFor(kafka);

builder.AddProject<Projects.FoodDelivery_Wasm>("food-delivery-wasm")
    .WithReference(api)
    .WaitFor(api);

builder.Build().Run();
