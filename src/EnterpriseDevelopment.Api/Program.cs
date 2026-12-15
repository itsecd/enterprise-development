using Microsoft.EntityFrameworkCore;
using EnterpriseDevelopment.Infrastructure.EFCore.Persistence;
using Scalar.AspNetCore;
using Confluent.Kafka;
using EnterpriseDevelopment.Api.BackgroundServices;
using EnterpriseDevelopment.Api.Exceptions;
using EnterpriseDevelopment.Api.Options;
using EnterpriseDevelopment.Application.Interfaces;
using EnterpriseDevelopment.Application.Repositories;
using EnterpriseDevelopment.Application.Services;
using Microsoft.Extensions.Options;
using System.Text;

Console.OutputEncoding = Encoding.UTF8;

var builder = WebApplication.CreateBuilder(args);

// Стандартные настройки Aspire
builder.AddServiceDefaults();

// OpenAPI
builder.Services.AddOpenApi();

// Контроллеры
builder.Services.AddControllers();

// Обработка исключений
builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();

// Подключение PostgreSQL через Aspire
builder.AddNpgsqlDbContext<ApplicationDbContext>("fooddeliverydb");

// Репозитории PostgreSQL
builder.Services.AddScoped<IRestaurantRepository, EfRestaurantRepository>();
builder.Services.AddScoped<IClientRepository, EfClientRepository>();
builder.Services.AddScoped<ICategoryRepository, EfCategoryRepository>();
builder.Services.AddScoped<IDishRepository, EfDishRepository>();
builder.Services.AddScoped<IOrderRepository, EfOrderRepository>();

// CRUD-сервисы
builder.Services.AddScoped<IRestaurantService, RestaurantService>();
builder.Services.AddScoped<IClientService, ClientService>();
builder.Services.AddScoped<ICategoryService, CategoryService>();
builder.Services.AddScoped<IDishService, DishService>();
builder.Services.AddScoped<IOrderService, OrderService>();

// Сервис аналитики
builder.Services.AddScoped<IAnalyticsService, AnalyticsService>();

var kafkaSection = builder.Configuration.GetSection(KafkaConsumerOptions.SectionName);
if (kafkaSection.GetValue<bool>(nameof(KafkaConsumerOptions.Enabled)))
{
    builder.Services.AddOptions<KafkaConsumerOptions>()
        .Bind(kafkaSection)
        .PostConfigure(options => options.BootstrapServers = builder.Configuration.GetConnectionString("kafka"))
        .Validate(options => !string.IsNullOrWhiteSpace(options.BootstrapServers) &&
            !string.IsNullOrWhiteSpace(options.Topic) && !string.IsNullOrWhiteSpace(options.GroupId),
            "Укажите строку подключения Kafka, топик и группу потребителей")
        .Validate(options => options.MaxRetries >= 0 && options.RetryDelayMilliseconds > 0,
            "Количество повторов не может быть отрицательным, а задержка должна быть положительной")
        .ValidateOnStart();

    builder.Services.AddSingleton<IConsumer<Ignore, string>>(services =>
    {
        var options = services.GetRequiredService<IOptions<KafkaConsumerOptions>>().Value;
        var config = new ConsumerConfig
        {
            BootstrapServers = options.BootstrapServers,
            GroupId = options.GroupId,
            AutoOffsetReset = AutoOffsetReset.Earliest,
            EnableAutoCommit = false,
            EnableAutoOffsetStore = false,
            AllowAutoCreateTopics = true
        };

        return new ConsumerBuilder<Ignore, string>(config).Build();
    });

    builder.Services.AddHostedService<KafkaOrderConsumer>();
    builder.Services.AddOptions<CatalogPublicationOptions>()
        .Bind(kafkaSection.GetRequiredSection("Catalog"))
        .Validate(options => !string.IsNullOrWhiteSpace(options.Topic) && options.IntervalMilliseconds > 0,
            "Укажите топик каталога и положительный интервал публикации")
        .ValidateOnStart();

    builder.Services.AddSingleton<IProducer<Null, string>>(services =>
    {
        var options = services.GetRequiredService<IOptions<KafkaConsumerOptions>>().Value;
        return new ProducerBuilder<Null, string>(new ProducerConfig
        {
            BootstrapServers = options.BootstrapServers,
            Acks = Acks.All,
            EnableIdempotence = true,
            MessageTimeoutMs = 10000
        }).Build();
    });

    builder.Services.AddHostedService<CatalogPublisher>();
}

var app = builder.Build();

// Применение миграций при локальном запуске
if (app.Environment.IsDevelopment())
{
    using var scope = app.Services.CreateScope();

    var context = scope.ServiceProvider
        .GetRequiredService<ApplicationDbContext>();

    await context.Database.MigrateAsync();
}

app.UseExceptionHandler();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.UseHttpsRedirection();

app.MapControllers();

// Эндпоинты проверки состояния приложения
app.MapDefaultEndpoints();

app.Run();
