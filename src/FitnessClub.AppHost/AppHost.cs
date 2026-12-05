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

// Генератор запускается как отдельный одноразовый процесс и передаёт поток контрактов по gRPC.
builder.AddProject<Projects.FitnessClub_Generator>("fitnessclub-generator")
    .WithReference(api)
    .WaitFor(api)
    .WithArgs("25");

builder.Build().Run();
