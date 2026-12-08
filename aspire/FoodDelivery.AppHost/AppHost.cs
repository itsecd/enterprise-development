var builder = DistributedApplication.CreateBuilder(args);

var sqlPassword = builder.AddParameter("sql-password", secret: true);

var sqlServer = builder.AddSqlServer("sqlserver", password: sqlPassword, port: 2433);
var sqlDb = sqlServer.AddDatabase("food-delivery-db");

builder.AddProject<Projects.FoodDelivery_Api>("food-delivery-api")
    .WithReference(sqlDb, "Database")
    .WaitFor(sqlDb);

builder.Build().Run();
