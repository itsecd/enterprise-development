var builder = DistributedApplication.CreateBuilder(args);

const string rabbitMqResourceName = "fooddelivery-rabbitmq";
const string queueName = "fooddelivery.orders";
const string connectRetryKey = "Aspire__RabbitMQ__Client__MaxConnectRetryCount";
const string connectRetryCount = "5";

var postgres = builder.AddPostgres("postgres");
var foodDeliveryDb = postgres.AddDatabase("fooddeliverydb");

var rabbitMq = builder.AddRabbitMQ(rabbitMqResourceName)
    .WithManagementPlugin();

builder.AddProject<Projects.FoodDelivery_Api>("fooddelivery-api")
    .WithEndpoint("http", endpoint =>
    {
        endpoint.IsProxied = false;
        endpoint.Port = 5180;
        endpoint.TargetPort = 5180;
    })
    .WithEndpoint("https", endpoint =>
    {
        endpoint.IsProxied = false;
        endpoint.Port = 7180;
        endpoint.TargetPort = 7180;
    })
    .WithReference(foodDeliveryDb)
    .WaitFor(foodDeliveryDb)
    .WithReference(rabbitMq)
    .WaitFor(rabbitMq)
    .WithEnvironment("RabbitMQ__QueueName", queueName)
    .WithEnvironment(connectRetryKey, connectRetryCount);

builder.AddProject<Projects.FoodDelivery_Generator_RabbitMq>(
        "fooddelivery-generator",
        launchProfileName: null)
    .WithHttpEndpoint()
    .WithEnvironment(
    "ASPNETCORE_HOSTINGSTARTUPEXCLUDEASSEMBLIES",
    "Microsoft.WebTools.ApiEndpointDiscovery")
    .WithReference(rabbitMq)
    .WaitFor(rabbitMq)
    .WithEnvironment("ASPNETCORE_ENVIRONMENT", builder.Environment.EnvironmentName)
    .WithEnvironment("RabbitMQ__QueueName", queueName)
    .WithEnvironment("RabbitMQ__ExchangeName", "fooddelivery")
    .WithEnvironment("RabbitMQ__RoutingKey", "orders.generated")
    .WithEnvironment(connectRetryKey, connectRetryCount)
    .WithEnvironment("Generator__BatchSize", "5")
    .WithEnvironment("Generator__PayloadLimit", "10")
    .WithEnvironment("Generator__WaitTimeSeconds", "1")
    .WithEnvironment("Generator__MaxCustomerId", "10")
    .WithEnvironment("Generator__RestaurantId", "1")
    .WithEnvironment("Generator__DishIds__0", "1")
    .WithEnvironment("Generator__DishIds__1", "2");

builder.Build().Run();