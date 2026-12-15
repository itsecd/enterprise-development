using FitnessClub.BookingEvents.Consumer.EntityEventHandlers;
using FitnessClub.Contracts.Dtos.Read;
using FitnessClub.Contracts.Messaging;
using FitnessClub.Infrastructure.Kafka;

var builder = Host.CreateApplicationBuilder(args);
builder.AddServiceDefaults();
builder.Services
    .AddKafka(builder.Configuration)
    .AddKafkaConsumer<BookingDto, BookingEventHandler>(KafkaStreams.Bookings);

builder.Build().Run();
