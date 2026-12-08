var builder = DistributedApplication.CreateBuilder(args);

const string database = "beautysalon";

var password = builder.AddParameter("MySqlPassword", true);

var beautySalonDb = builder.AddMySql("mysql", password: password)
    .AddDatabase(database);

var rabbitMq = builder.AddRabbitMQ("beautysalon-rabbitmq")
    .WithManagementPlugin();

var api = builder.AddProject<Projects.BeautySalon_Api>("beautysalon-api")
    .WithReference(beautySalonDb, "MySQL")
    .WithReference(rabbitMq)
    .WaitFor(beautySalonDb)
    .WaitFor(rabbitMq);

builder.AddProject<Projects.BeautySalon_Generator_RabbitMq>("beautysalon-generator-rabbitmq")
    .WithReference(rabbitMq)
    .WaitFor(rabbitMq)
    .WaitFor(api);

builder.Build().Run();
