var builder = DistributedApplication.CreateBuilder(args);

var mysql = builder.AddMySql("mysql").WithDataVolume("hotel-mysql-data");

var hotelDb = mysql.AddDatabase("HotelDb");

var nats = builder.AddNats("nats").WithJetStream();

builder.AddProject<Projects.Hotel_Api_Host>("hotel-api")
    .WithReference(hotelDb)
    .WithReference(nats)
    .WaitFor(hotelDb)
    .WaitFor(nats);

builder.AddProject<Projects.Hotel_Generator_Nats_Host>("hotel-generator-nats-host")
    .WithReference(nats)
    .WaitFor(nats);

builder.Build().Run();
