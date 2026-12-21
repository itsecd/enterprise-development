using System.Text;
Console.OutputEncoding = Encoding.UTF8;
Console.InputEncoding = Encoding.UTF8;

var builder = DistributedApplication.CreateBuilder(args);

var batchSize = builder.AddParameter("GeneratorBatchSize");
var waitTime = builder.AddParameter("GeneratorWaitTime");
var maxCount = builder.AddParameter("GeneratorMaxCount");

var natsRequestSubject = builder.AddParameter("NatsRequestSubject");
var natsStream = builder.AddParameter("NatsStream");
var natsSubject = builder.AddParameter("NatsSubject");
var natsConsumer = builder.AddParameter("NatsConsumer");

// Поднимаем контейнер MySQL с томом для сохранения данных
var mysql = builder.AddMySql("mysql")
    .WithDataVolume("vetclinic-mysql-var19-data");

// Объявляем базу данных внутри сервера
var vetDb = mysql.AddDatabase("vetclinicdb");

// добавляем брокер сообщений 
var nats = builder.AddNats("nats").WithJetStream();
var api = builder.AddProject<Projects.VetClinic_Api_Host>("vetclinic-api")
    .WithReference(vetDb)
    .WithReference(nats)
    .WithEnvironment("Nats__RequestSubject", natsRequestSubject)
    .WithEnvironment("Nats__StreamName", natsStream)
    .WithEnvironment("Nats__SubjectName", natsSubject)
    .WithEnvironment("Nats__ConsumerName", natsConsumer)
    .WaitFor(vetDb)
    .WaitFor(nats);

builder.AddProject<Projects.VetClinic_Generator_Host>("vetclinic-generator")
    .WithReference(nats)
    .WithEnvironment("Nats__RequestSubject", natsRequestSubject)
    .WithEnvironment("Nats__StreamName", natsStream)
    .WithEnvironment("Nats__SubjectName", natsSubject)
    .WithEnvironment("Generator__BatchSize", batchSize)
    .WithEnvironment("Generator__MaxCount", maxCount)
    .WithEnvironment("Generator__WaitTime", waitTime)
    .WaitFor(nats);

builder.AddProject<Projects.VetClinic_Wasm>("vetclinic-wasm")
    .WithReference(api)
    .WaitFor(api);


builder.Build().Run();