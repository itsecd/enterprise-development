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

builder.Build().Run();
