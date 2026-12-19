using BeautySalon.Generator;

var builder = Host.CreateApplicationBuilder(args);
builder.AddServiceDefaults();

builder.Services.AddOptions<GeneratorOptions>()
    .BindConfiguration("Generator")
    .PostConfigure(options =>
        options.BootstrapServers = builder.Configuration.GetConnectionString("kafka") ?? string.Empty)
    .Validate(options => !string.IsNullOrWhiteSpace(options.BootstrapServers),
        "Строка подключения к Kafka не задана.")
    .Validate(options => !string.IsNullOrWhiteSpace(options.Topic),
        "Название топика Kafka не задано.")
    .Validate(options => options.Count > 0 && options.IntervalSeconds >= 0
        && options.RetryDelaySeconds > 0 && options.MessageTimeoutSeconds > 0,
        "Проверьте количество записей и временные интервалы генератора.")
    .Validate(options => HasValidIds(options.ClientIds) && HasValidIds(options.MasterIds)
        && HasValidIds(options.ServiceIds),
        "Списки идентификаторов не должны быть пустыми и должны содержать только положительные значения.")
    .ValidateOnStart();

builder.Services.AddHostedService<AppointmentProducer>();

await builder.Build().RunAsync();

static bool HasValidIds(int[] ids) => ids.Length > 0 && ids.All(id => id > 0);
