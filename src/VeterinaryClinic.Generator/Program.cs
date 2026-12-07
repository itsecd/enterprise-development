using VeterinaryClinic.Generator;
using VeterinaryClinic.ServiceDefaults;

var builder = Host.CreateApplicationBuilder(args);
builder.AddServiceDefaults();
builder.Services.AddOptions<GeneratorOptions>()
    .BindConfiguration("Generator")
    .PostConfigure(options =>
    {
        options.ConnectionString = builder.Configuration.GetConnectionString("rabbitmq") ?? string.Empty;
        if (options.PetIds is not { Length: > 0 })
        {
            options.PetIds = options.PetId is { } petId ? [petId] : [1, 2, 3];
        }

        if (options.VeterinarianIds is not { Length: > 0 })
        {
            options.VeterinarianIds = options.VeterinarianId is { } veterinarianId ? [veterinarianId] : [1, 2];
        }
    })
    .Validate(options => !string.IsNullOrWhiteSpace(options.ConnectionString),
        "Строка подключения к RabbitMQ не задана.")
    .Validate(options => options.PetIds.All(id => id > 0) && options.VeterinarianIds.All(id => id > 0)
        && options.IntervalSeconds > 0 && options.Count > 0,
        "Идентификаторы, интервал и число приёмов должны быть положительными.")
    .ValidateOnStart();

builder.Services.AddHostedService<AppointmentGenerator>();
await builder.Build().RunAsync();
