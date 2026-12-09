using Hotel.Generator;
using Hotel.Generator.Grpc.Host.Options;
using Hotel.Generator.Grpc.Host.Services;
using Hotel.ServiceDefaults;

var builder = Host.CreateApplicationBuilder(args);

builder.AddServiceDefaults();

builder.Services.Configure<BookingStreamingOptions>(builder.Configuration.GetSection("BookingStreaming"));

builder.Services.AddSingleton<BookingGenerator>();

builder.Services.AddHostedService<BookingStreamingService>();

var host = builder.Build();
host.Run();