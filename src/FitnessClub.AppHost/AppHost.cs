var builder = DistributedApplication.CreateBuilder(args);

var sql = builder.AddSqlServer("sql")
    .WithDataVolume()
    .AddDatabase("fitnessclub");

var kafka = builder.AddKafka("kafka");

var api = builder.AddProject<Projects.FitnessClub_Api>("fitnessclub-api")
    .WithReference(sql)
    .WithReference(kafka)
    .WaitFor(sql)
    .WaitFor(kafka);

// Генератор — отдельное приложение, сам публикует контракты в Kafka (вариант 35).
// Ссылается на Kafka (а не на API) и ждёт готовности брокера; API читает топик через consumer.
builder.AddProject<Projects.FitnessClub_Generator>("fitnessclub-generator")
    .WithReference(kafka)
    .WaitFor(kafka)
    .WithArgs("25");

// Клиент (Blazor WebAssembly): ClientHost раздаёт статику WASM-приложения
// и проксирует запросы /api/* на REST-сервер через YARP.
builder.AddProject<Projects.FitnessClub_ClientHost>("fitnessclub-client")
    .WithEnvironment("ApiEndpoint", api.GetEndpoint("http"))
    .WaitFor(api)
    .WithHttpHealthCheck("/health");

builder.Build().Run();
