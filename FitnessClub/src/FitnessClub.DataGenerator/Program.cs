using FitnessClub.Contracts.Dtos.Read;
using FitnessClub.DataGenerator;
using FitnessClub.DataGenerator.Clients;
using FitnessClub.DataGenerator.Generators;
using FitnessClub.Infrastructure.Kafka;

var builder = Host.CreateApplicationBuilder(args);
builder.AddServiceDefaults();
builder.Services
    .AddKafka(builder.Configuration)
    .AddKafkaPublisher<BookingDto>();
builder.Services.AddHttpClient("FitnessClubApi", client =>
{
    client.BaseAddress = new Uri("http://fitnessclub-api");
});
builder.Services.AddSingleton<FitnessClubApiClient>();
builder.Services.AddSingleton<BookingGenerator>();
builder.Services.AddHostedService<Worker>();

builder.Build().Run();