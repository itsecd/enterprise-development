using AutoServiceLab.Generator.Nats.Host.Options;
using AutoServiceLab.Generator.Nats.Host.Services;
using AutoServiceLab.ServiceDefaults;

var builder = Host.CreateApplicationBuilder(args);

builder.AddServiceDefaults();

builder.AddNatsClient("nats");

builder.Services.Configure<NatsGeneratorOptions>(
    builder.Configuration.GetSection(NatsGeneratorOptions.SectionName));

builder.Services.AddHostedService<NatsOrderGeneratorWorker>();

var host = builder.Build();

host.Run();
