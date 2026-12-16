var builder = DistributedApplication.CreateBuilder(args);

// 1. SQL Server + база данных
var sqlServer = builder.AddSqlServer("sql");
var database = sqlServer.AddDatabase("beautysalondb");

// 2. RabbitMQ
var messaging = builder.AddRabbitMQ("messaging");

// 3. Сервер приложений
var server = builder.AddDotnetProject("beauty-salon-server", "../BeautySalon.Server/BeautySalon.Server.csproj")
    .WithReference(database)
    .WithReference(messaging)
    .WaitFor(database)
    .WaitFor(messaging);

// 4. Генератор данных
var dataGenerator = builder.AddDotnetProject("data-generator", "../BeautySalon.DataGenerator/BeautySalon.DataGenerator.csproj")
    .WithReference(server)
    .WaitFor(server);

var webApp = builder.AddDotnetProject("beauty-salon-webapp", "../BeautySalon.WebApp/BeautySalon.WebApp.csproj")
    .WithReference(server)
    .WaitFor(server);

builder.Build().Run();