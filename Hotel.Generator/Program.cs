using Hotel.Generator;

var builder = Host.CreateApplicationBuilder(args);

builder.AddRabbitMQClient("messaging");
builder.Services.AddHostedService<Worker>();

var host = builder.Build();
host.Run();
