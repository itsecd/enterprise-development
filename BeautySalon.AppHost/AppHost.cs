using Aspire.Hosting;

var builder = DistributedApplication.CreateBuilder(args);

// Добавляем MS SQL Server
var sqlServer = builder.AddSqlServer("sql")
    .WithDataVolume();

// Создаем базу данных внутри сервера
var database = sqlServer.AddDatabase("beauty-salon-db");

// Добавляем наш сервер приложений и связываем его с БД
var server = builder.AddDotnetProject("beauty-salon-server", "../BeautySalon.Server/BeautySalon.Server.csproj")
    .WithReference(database)
    .WaitFor(database);

builder.Build().Run();