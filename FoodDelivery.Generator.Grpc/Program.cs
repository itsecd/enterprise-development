using FoodDelivery.Generator.Domain;
using FoodDelivery.Generator.Grpc.Presentation;

var builder = WebApplication.CreateBuilder(args);

builder.AddServiceDefaults();
builder.Services.AddGrpc(options => options.EnableDetailedErrors = builder.Environment.IsDevelopment());
builder.Services.AddSingleton<OrderGenerator>();

var app = builder.Build();

app.MapDefaultEndpoints();
app.MapGrpcService<FoodDeliveryGrpcServer>();

app.Run();
