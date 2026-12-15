var builder = DistributedApplication.CreateBuilder(args);

// MySQL в Docker-контейнере (версия 8.4 совпадает с версией в CarWashDbContext.MySqlVersion).
// phpMyAdmin — веб-интерфейс для просмотра таблиц.
var mysql = builder.AddMySql("mysql")
    .WithImageTag("8.4")
    .WithPhpMyAdmin();

// База данных внутри сервера MySQL. Имя "carwashdb" — то же, что ищет Api в строках подключения
var carWashDb = mysql.AddDatabase("carwashdb");

// Брокер сообщений NATS с включённым JetStream (хранилищем сообщений).
// Имя "nats" должно совпадать с OrderMessaging.NatsResourceName
var nats = builder.AddNats("nats")
    .WithJetStream();

// Сервер получает строки подключения к БД и к NATS и стартует только после того, как они готовы
builder.AddProject<Projects.CarWash_Api>("carwash-api")
    .WithReference(carWashDb)
    .WaitFor(carWashDb)
    .WithReference(nats)
    .WaitFor(nats);

// Генератор контрактов: знает только про NATS, к БД и серверу не подключается
builder.AddProject<Projects.CarWash_Generator>("carwash-generator")
    .WithReference(nats)
    .WaitFor(nats);

builder.Build().Run();