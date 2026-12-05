using FitnessClub.Generator;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

// Генератор — отдельное приложение: из серверных проектов подключена только библиотека контрактов.
// Конфигурация (адрес API, размер и число пакетов, интервал, сид) берётся из appsettings.json
// и переменных окружения Aspire (service discovery). Аргумент командной строки переопределяет BatchSize.
var builder = Host.CreateApplicationBuilder(args);

// Адрес gRPC-эндпоинта API: Aspire service discovery → переменная Api__Address → appsettings.
var apiAddress =
    builder.Configuration["services__fitnessclub-api__https__0"]
    ?? builder.Configuration["services__fitnessclub-api__http__0"]
    ?? builder.Configuration["Api:Address"]
    ?? builder.Configuration["Api__Address"]
    ?? "https://localhost:7064";

builder.Configuration["Generator:ApiAddress"] = apiAddress;

// Аргумент командной строки (как раньше) переопределяет размер пакета.
if (args.Length > 0 && int.TryParse(args[0], out var batchSize))
    builder.Configuration["Generator:BatchSize"] = Math.Clamp(batchSize, 1, 10000).ToString();

builder.Services.AddOptions<GeneratorOptions>()
    .Bind(builder.Configuration.GetSection("Generator"))
    .ValidateDataAnnotations()
    .ValidateOnStart();

builder.Services.AddSingleton(provider =>
    new BookingGenerator(provider.GetRequiredService<Microsoft.Extensions.Options.IOptions<GeneratorOptions>>().Value.Seed));
builder.Services.AddSingleton<GrpcBookingPublisher>(provider =>
{
    var opts = provider.GetRequiredService<Microsoft.Extensions.Options.IOptions<GeneratorOptions>>().Value;
    var logger = provider.GetRequiredService<ILogger<GrpcBookingPublisher>>();
    return new GrpcBookingPublisher(opts.ApiAddress, logger);
});
builder.Services.AddHostedService<GeneratorWorker>();

await builder.Build().RunAsync();
