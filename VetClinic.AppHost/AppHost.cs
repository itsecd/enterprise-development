using System.Text;

Console.OutputEncoding = Encoding.UTF8;
Console.InputEncoding = Encoding.UTF8;

var builder = DistributedApplication.CreateBuilder(args);

// Поднимаем контейнер MySQL с томом для сохранения данных
var mysql = builder.AddMySql("mysql")
    .WithDataVolume();

// Объявляем базу данных внутри сервера
var vetDb = mysql.AddDatabase("vetclinicdb");

// Передаем ссылку на БД
builder.AddProject("vetclinic-api", "../VetClinic.Api.Host/VetClinic.Api.Host.csproj")
    .WithReference(vetDb)
    .WaitFor(vetDb);

builder.Build().Run();