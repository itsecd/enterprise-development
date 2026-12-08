using Confluent.Kafka;
using EnterpriseDevelopment.Generator.Options;
using EnterpriseDevelopment.Generator.Services;
using System.Text;

Console.OutputEncoding = Encoding.UTF8;

var builder = Host.CreateApplicationBuilder(args);

builder.AddServiceDefaults();

builder.Services
    .AddOptions<OrderGenerationOptions>()
    .Bind(builder.Configuration.GetRequiredSection(OrderGenerationOptions.SectionName))
    .Validate(options => options.BatchCount > 0 && options.BatchSize > 0,
        "Количество пакетов и заказов в пакете должно быть положительным")
    .Validate(options => options.DelayMilliseconds >= 0,
        "Задержка между пакетами не может быть отрицательной")
    .Validate(options => options.MaxDishesPerOrder > 0,
        "Максимальное количество блюд в заказе должно быть положительным")
    .Validate(options => options.MinDeliveryMinutes > 0 &&
        options.MaxDeliveryMinutes >= options.MinDeliveryMinutes,
        "Укажите положительный диапазон длительности доставки")
    .ValidateOnStart();

builder.Services.AddSingleton<OrderGenerator>();

builder.Services
    .AddOptions<KafkaOptions>()
    .Bind(builder.Configuration.GetRequiredSection(KafkaOptions.SectionName))
    .Validate(options => !string.IsNullOrWhiteSpace(options.Topic),
        "Укажите название топика Kafka для сгенерированных заказов")
    .ValidateOnStart();

builder.AddKafkaProducer<Null, string>(connectionName: "kafka");
builder.Services.AddSingleton<KafkaOrderProducer>();

var catalogSection = builder.Configuration.GetRequiredSection("Kafka:Catalog");
builder.Services.AddOptions<CatalogSubscriptionOptions>()
    .Bind(catalogSection)
    .Validate(options => !string.IsNullOrWhiteSpace(options.Topic) &&
        !string.IsNullOrWhiteSpace(options.GroupIdPrefix) &&
        options.WaitTimeoutSeconds > 0 && options.RetryDelayMilliseconds > 0,
        "Укажите топик каталога, префикс группы, положительное время ожидания и задержку повторов")
    .ValidateOnStart();

builder.AddKafkaConsumer<Ignore, string>("kafka", configureSettings: settings =>
{
    settings.DisableHealthChecks = true;
    settings.Config.GroupId = $"{catalogSection[nameof(CatalogSubscriptionOptions.GroupIdPrefix)]}-{Guid.NewGuid():N}";
    settings.Config.AutoOffsetReset = AutoOffsetReset.Latest;
    settings.Config.EnableAutoCommit = false;
    settings.Config.AllowAutoCreateTopics = true;
});

builder.Services.AddSingleton<KafkaCatalogReader>();
builder.Services.AddHostedService<OrderGenerationWorker>();

await builder.Build().RunAsync();
