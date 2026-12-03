var builder = DistributedApplication.CreateBuilder(args);

var mysql = builder.AddMySql("fooddelivery-mysql")
    .WithDataVolume("fooddelivery-mysql-data");

var foodDeliveryDb = mysql.AddDatabase("fooddeliverydb");

builder.AddProject<Projects.FoodDelivery_Api>("fooddelivery-api")
    .WithReference(foodDeliveryDb)
    .WaitFor(foodDeliveryDb);

builder.Build().Run();
