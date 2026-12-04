using DryCleaner.Generator;
using DryCleaner.Generator.Grpc.Host.Services;
using DryCleaner.Generator.Grpc.Host.Options;

Console.OutputEncoding = System.Text.Encoding.UTF8;

var builder = WebApplication.CreateBuilder(args);

builder.AddServiceDefaults();

builder.Services.AddGrpc();
builder.Services.AddSingleton<OrderGenerator>();

builder.Services.Configure<OrderStreamingOptions>(
    builder.Configuration.GetSection("OrderStreaming"));

var app = builder.Build();

app.MapGrpcService<OrderStreamingService>();

app.MapDefaultEndpoints();

app.Run();