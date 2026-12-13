var builder = DistributedApplication.CreateBuilder(args);

var database = builder.AddSqlServer("sql")
    .AddDatabase("museumdb");

var rabbitmq = builder.AddRabbitMQ("rabbitmq")
    .WithManagementPlugin();

builder.AddProject<Projects.Museum_Api>("museum-api")
    .WithReference(database)
    .WithReference(rabbitmq)
    .WaitFor(database)
    .WaitFor(rabbitmq);

builder.AddProject<Projects.Museum_Generator>("museum-generator")
    .WithReference(rabbitmq)
    .WaitFor(rabbitmq);

builder.Build().Run();
