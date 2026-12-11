using CarWash.Generator.Grpc.Presentation;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddGrpc();
builder.Services.AddHealthChecks();

var app = builder.Build();

app.MapHealthChecks("/health");
app.MapGrpcService<CarWashGrpcServer>();

app.Run();