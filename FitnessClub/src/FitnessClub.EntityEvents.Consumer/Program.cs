using FitnessClub.Contracts.Dtos.Read;
using FitnessClub.Contracts.Messaging;
using FitnessClub.EntityEvents.Consumer.EntityEventHandlers;
using FitnessClub.Infrastructure.Kafka;

var builder = Host.CreateApplicationBuilder(args);
builder.AddServiceDefaults();
builder.Services.AddKafkaConfiguration(builder.Configuration);
builder.AddKafkaProducer<string, string>("kafka");
builder.AddEntityEventConsumer<BookingDto, BookingEventHandler>(KafkaStreams.Bookings);

builder.Build().Run();
