var builder = DistributedApplication.CreateBuilder(args);

var sqlServer = builder.AddSqlServer("sql")
    .WithDataVolume(); 

var db = sqlServer.AddDatabase("FitnesClubDb");

var api = builder.AddProject<Projects.FitnesClub_Api>("api")
    .WithReference(db)
    .WaitFor(db)
    .WithHttpHealthCheck("/health");

builder.AddProject<Projects.FitnesClub_Generator>("generator")
    .WithArgs(api.GetEndpoint("https"))
    .WaitFor(api);

builder.Build().Run();