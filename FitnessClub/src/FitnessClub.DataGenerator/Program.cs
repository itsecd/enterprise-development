using FitnessClub.Contracts.Interfaces;
using FitnessClub.DataGenerator;
using FitnessClub.DataGenerator.Clients;
using FitnessClub.DataGenerator.Generators;
using FitnessClub.Infrastructure.Kafka;

var builder = Host.CreateApplicationBuilder(args);
builder.AddServiceDefaults();

builder.AddKafkaMessageProducer();
builder.Services.AddKafkaConfiguration(builder.Configuration);
builder.Services.AddSingleton<IBookingPublisher, KafkaBookingPublisher>();
builder.Services.AddHttpClient("FitnessClubApi", client =>
{
    client.BaseAddress = new Uri("http://fitnessclub-api");
});
builder.Services.AddMemoryCache();
builder.Services.AddSingleton<FitnessClubApiClient>();
builder.Services.AddSingleton<BookingGenerator>();
builder.Services.AddHostedService<Worker>();

builder.Build().Run();
