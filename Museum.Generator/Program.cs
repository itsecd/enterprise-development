using Museum.Generator;

var builder = Host.CreateApplicationBuilder(args);
builder.Services.AddSingleton<MuseumDataGenerator>();
builder.Services.AddHostedService<Worker>();

var host = builder.Build();
host.Run();
