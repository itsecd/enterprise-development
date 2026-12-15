var builder = Host.CreateApplicationBuilder(args);
builder.AddServiceDefaults();
builder.Services
    .AddKafka(builder.Configuration)
    .AddKafkaConsumer<BookingDto, BookingEventHandler>();

builder.Build().Run();
