using Confluent.Kafka;
using FitnessClub.Bookings.Consumer;
using FitnessClub.Infrastructure.Kafka;

var builder = Host.CreateApplicationBuilder(args);
builder.AddServiceDefaults();
builder.Services.AddKafkaConfiguration(builder.Configuration);
builder.AddKafkaMessageProducer();
builder.AddKafkaConsumer<string, string>("kafka", configureSettings: settings =>
{
    settings.Config.GroupId = builder.Configuration["Kafka:ConsumerGroupId"];
    settings.Config.AutoOffsetReset = AutoOffsetReset.Earliest;
    settings.Config.EnableAutoCommit = true;
    settings.Config.EnableAutoOffsetStore = false;
    settings.Config.AllowAutoCreateTopics = false;
    settings.Config.TopicMetadataRefreshIntervalMs = 10000;
});

builder.Services.AddHttpClient("FitnessClubApi", client =>
{
    client.BaseAddress = new Uri("http://fitnessclub-api");
});

builder.Services.AddSingleton<KafkaFailurePublisher>();
builder.Services.AddSingleton<BookingMessageHandler>();
builder.Services.AddHostedService<BookingConsumerWorker>();

builder.Build().Run();
