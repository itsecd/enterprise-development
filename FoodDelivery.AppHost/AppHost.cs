var builder = DistributedApplication.CreateBuilder(args);

var sqlServer = builder.AddSqlServer("sqlserver")
    .AddDatabase("FoodDeliveryDb");

builder.AddProject<Projects.FoodDelivery_Api>("api")
    .WithReference(sqlServer)
    .WaitFor(sqlServer);

builder.Build().Run();
