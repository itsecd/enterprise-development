using VetClinic.Generator.Generator;
using VetClinic.Generator.Host;
using VetClinic.Generator.Services;
using VetClinic.Nats;
using VetClinic.ServiceDefaults;
Console.OutputEncoding = System.Text.Encoding.UTF8;

var builder = WebApplication.CreateBuilder(args);

builder.AddServiceDefaults();

builder.AddNatsClient("nats");
builder.AddNatsJetStream();
builder.Services.Configure<NatsOptions>(
    builder.Configuration.GetSection(NatsOptions.SectionName));

builder.Services.AddSingleton<AppointmentGenerator>();
builder.Services.AddScoped<IProducerService, VetClinicNatsProducer>();
builder.Services.AddScoped<GeneratorService>();
builder.Services.AddHostedService<GeneratorCommandWorker>();

var app = builder.Build();

app.Run();