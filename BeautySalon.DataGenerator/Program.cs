using BeautySalon.DataGenerator;

var builder = Host.CreateApplicationBuilder(args);

builder.AddServiceDefaults();

builder.Services.AddHostedService<DataGeneratorWorker>();

var host = builder.Build();
host.Run();