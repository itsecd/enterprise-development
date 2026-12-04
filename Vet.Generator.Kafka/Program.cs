using Vet.Generator.Kafka;

var builder = Host.CreateApplicationBuilder(args);
builder.Services.AddAppointmentGenerator(builder.Configuration);
await builder.Build().RunAsync();
