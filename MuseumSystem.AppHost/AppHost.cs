var builder = DistributedApplication.CreateBuilder(args);

var postgres = builder.AddPostgres("postgres");
var museumDb = postgres.AddDatabase("museumdb");

// Брокер сообщений: через него генератор передает контракты билетов серверу
var rabbitmq = builder.AddRabbitMQ("rabbitmq")
    .WithManagementPlugin();

var api = builder.AddProject<Projects.MuseumSystem_Api>("museum-api")
    .WithReference(museumDb)
    .WithReference(rabbitmq)
    .WaitFor(museumDb)
    .WaitFor(rabbitmq);

// Отдельный сервис генерации контрактов
builder.AddProject<Projects.MuseumSystem_Generator>("museum-generator")
    .WithReference(rabbitmq)
    .WaitFor(rabbitmq);

builder.Build().Run();
