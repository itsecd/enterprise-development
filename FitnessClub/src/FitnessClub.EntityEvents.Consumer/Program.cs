using Confluent.Kafka;
using FitnessClub.EntityEvents.Consumer;
using FitnessClub.Infrastructure.Kafka;
using Microsoft.Extensions.Http.Resilience;

var builder = Host.CreateApplicationBuilder(args);
builder.AddServiceDefaults();
builder.Services.AddKafkaConfiguration(builder.Configuration);
builder.AddBookingProducer();
builder.AddKafkaConsumer<string, string>("kafka", configureSettings: settings =>
{
    settings.Config.GroupId = builder.Configuration["Kafka:ConsumerGroupId"];
    settings.Config.AutoOffsetReset = AutoOffsetReset.Earliest;
    settings.Config.EnableAutoCommit = false;
    settings.Config.EnableAutoOffsetStore = false;
    settings.Config.AllowAutoCreateTopics = false;
});

builder.Services.AddHttpClient("FitnessClubApi", client =>
{
    client.BaseAddress = new Uri("http://fitnessclub-api");
});
builder.Services.PostConfigureAll<HttpStandardResilienceOptions>(options =>
    options.Retry.ShouldHandle = static _ => ValueTask.FromResult(false));

builder.Services.AddSingleton<KafkaFailurePublisher>();
builder.Services.AddSingleton<BookingMessageHandler>();
builder.Services.AddHostedService<BookingConsumerWorker>();

builder.Build().Run();
