using Museum.Generator;

var builder = Host.CreateApplicationBuilder(args);

builder.AddServiceDefaults();

builder.Services.Configure<GeneratorOptions>(
    builder.Configuration.GetSection("Generator"));
builder.Services.AddSingleton<TicketContractGenerator>();
builder.Services.AddHostedService<Worker>();

builder.Build().Run();
