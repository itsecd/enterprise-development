using Google.Protobuf.WellKnownTypes;

var builder = DistributedApplication.CreateBuilder(args);

/// <summary>
/// Создание базы данных
/// </summary>
var mysql = builder.AddMySql("mysql");
var db = mysql.AddDatabase("cleaningdb");

/// <summary>
/// Создание брокера сообщений RabbitMQ с веб-панелью управления
/// </summary>
var rabbitmq = builder.AddRabbitMQ("messaging")
    .WithManagementPlugin();

/// <summary>
/// Добавляем API и связываем с БД и брокером сообщений
/// </summary>
var api = builder.AddProject<Projects.DryCleaning_Api>("drycleaning-api")
    .WithReference(db)
    .WithReference(rabbitmq)
    .WaitFor(db)
    .WaitFor(rabbitmq);

/// <summary>
/// Добавляем сервис-генератор заказов и связываем с брокером сообщений
/// </summary>
builder.AddProject<Projects.DryCleaning_Generator>("drycleaning-generator")
    .WithReference(rabbitmq)
    .WaitFor(rabbitmq);

/// <summary>
/// Добавляем клиентское приложение Blazor WebAssembly
/// </summary>
builder.AddProject<Projects.DryCleaning_Web>("drycleaning-web")
    .WithReference(api)
    .WaitFor(api);

builder.Build().Run();
