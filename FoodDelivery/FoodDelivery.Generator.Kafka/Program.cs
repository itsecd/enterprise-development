using FoodDelivery.Application.Contracts.Orders;
using FoodDelivery.Generator.Kafka;

var builder = Host.CreateApplicationBuilder(args);

builder.Services.AddOptions<GeneratorOptions>()
    .BindConfiguration("Generator")
    .Validate(options => options.BatchSize > 0, "Размер партии должен быть положительным.")
    .Validate(options => options.PayloadLimit >= 0, "Количество заказов не может быть отрицательным.")
    .Validate(options => options.WaitTime >= 0 && TimeSpan.FromSeconds(options.WaitTime).TotalMilliseconds < uint.MaxValue,
        "Пауза должна быть неотрицательной и укладываться в допустимое время ожидания.")
    .ValidateOnStart();

builder.AddKafkaProducer<int, OrderRequest>("kafka",
    settings =>
    {
        settings.Config.EnableIdempotence = true;
        settings.Config.ReconnectBackoffMs = 1000;
        settings.Config.ReconnectBackoffMaxMs = 10000;
    },
    producerBuilder => producerBuilder.SetValueSerializer(new OrderRequestSerializer()));
builder.Services.AddHostedService<OrderGeneratorService>();

await builder.Build().RunAsync();
