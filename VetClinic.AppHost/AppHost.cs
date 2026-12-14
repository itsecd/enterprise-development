using System.Text;
Console.OutputEncoding = Encoding.UTF8;
Console.InputEncoding = Encoding.UTF8;

var builder = DistributedApplication.CreateBuilder(args);



// Поднимаем контейнер MySQL с томом для сохранения данных
var mysql = builder.AddMySql("mysql")
    .WithDataVolume();

// Объявляем базу данных внутри сервера
var vetDb = mysql.AddDatabase("vetclinicdb");

// добавляем брокер сообщений 
var nats = builder.AddNats("nats").WithJetStream();
builder.AddProject<Projects.VetClinic_Api_Host>("vetclinic-api")
    .WithReference(vetDb)
    .WithReference(nats)
    .WaitFor(vetDb)
    .WaitFor(nats);

builder.AddProject<Projects.VetClinic_Generator_Host>("vetclinic-generator")
    .WithReference(nats)
    .WaitFor(nats);


builder.Build().Run();