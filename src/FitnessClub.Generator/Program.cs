using FitnessClub.Generator;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

// Генератор — отдельное приложение: из серверных проектов подключена только библиотека контрактов.
// По варианту 35 генератор сам является Kafka-продюсером и публикует контракты в топик
// fitnessclub-bookings, которые затем читаются и сохраняются в БД потребителем на стороне API.
// Bootstrap-сервер Kafka берётся только из ConnectionStrings:kafka (Aspire service discovery);
// при отсутствии — приложение падает с понятной ошибкой, без захардкоженных адресов.
var builder = Host.CreateApplicationBuilder(args);

var kafkaBootstrap = builder.Configuration.GetConnectionString("kafka")
    ?? throw new InvalidOperationException(
        "Не задана строка подключения ConnectionStrings:kafka. " +
        "Запускайте генератор через Aspire или задайте переменную ConnectionStrings__kafka.");

// Аргумент командной строки переопределяет размер пакета.
if (args.Length > 0 && int.TryParse(args[0], out var batchSize))
    builder.Configuration["Generator:BatchSize"] = Math.Clamp(batchSize, 1, 10000).ToString();

builder.Services.AddOptions<GeneratorOptions>()
    .Bind(builder.Configuration.GetSection("Generator"))
    .ValidateDataAnnotations()
    .ValidateOnStart();

builder.Services.AddSingleton(provider =>
    new BookingGenerator(provider.GetRequiredService<IOptions<GeneratorOptions>>().Value.Seed));
builder.Services.AddSingleton<KafkaBookingPublisher>(provider =>
{
    var opts = provider.GetRequiredService<IOptions<GeneratorOptions>>().Value;
    var logger = provider.GetRequiredService<ILogger<KafkaBookingPublisher>>();
    return new KafkaBookingPublisher(kafkaBootstrap, opts.Topic, logger);
});
builder.Services.AddHostedService<GeneratorWorker>();

await builder.Build().RunAsync();
