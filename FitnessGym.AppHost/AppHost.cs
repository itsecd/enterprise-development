var builder = DistributedApplication.CreateBuilder(args);

var mysql = builder.AddMySql("mysql")
    .WithDataVolume("fitnessgym-mysql-data");

var fitnessGymDb = mysql.AddDatabase("fitnessgymdb");

builder.AddProject<Projects.FitnessGym_Api>("fitnessgym-api")
    .WithUrl("/scalar/v1", "Scalar")
    .WithHttpHealthCheck("/health")
    .WithReference(fitnessGymDb)
    .WaitFor(fitnessGymDb);

builder.Build().Run();
