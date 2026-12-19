var builder = DistributedApplication.CreateBuilder(args);

// SQL Server в контейнере Docker. Данные хранятся в томе и сохраняются между запусками
var sqlServer = builder.AddSqlServer("sql")
    .WithDataVolume("autoservice-sql-data");

var database = sqlServer.AddDatabase("autoservice");

// NATS с JetStream: сообщения хранятся на диске, поэтому заказы дождутся API, даже если он недоступен
var nats = builder.AddNats("nats")
    .WithJetStream()
    .WithDataVolume("autoservice-nats-data");

var api = builder.AddProject<Projects.AutoService_Api>("api")
    .WithReference(database)
    .WithReference(nats)
    .WaitFor(database)
    .WaitFor(nats)
    .WithHttpHealthCheck("/health");

// Генератор берёт из API автомобили, механиков и виды работ, поэтому запускается после него
builder.AddProject<Projects.AutoService_Generator>("generator")
    .WithReference(nats)
    .WithReference(api)
    .WaitFor(nats)
    .WaitFor(api);

builder.Build().Run();
