using Confluent.Kafka;
using Salon.Contracts.Dtos;
using Salon.Generator.Messaging;
using Salon.Generator.Options;
using Salon.Generator.Services;
using Salon.ServiceDefaults;

var builder = WebApplication.CreateBuilder(args);

builder.AddServiceDefaults();

// Настройки генерации читаются из раздела Generator и проверяются при запуске
builder.Services.AddOptions<GeneratorOptions>()
    .BindConfiguration(GeneratorOptions.SectionName)
    .ValidateDataAnnotations()
    .ValidateOnStart();

// Настройки отправки читаются из раздела Kafka: имя топика и повторные попытки
builder.Services.AddOptions<KafkaOptions>()
    .BindConfiguration(KafkaOptions.SectionName)
    .ValidateDataAnnotations()
    .ValidateOnStart();

// Продюсер Kafka: адрес брокера приходит от Aspire по имени ресурса.
// Одна попытка отправки длится не дольше 5 секунд, дальше решает наша логика повторов
builder.AddKafkaProducer<Null, IList<CreateAppointmentDto>>("salon-kafka",
    settings => settings.Config.MessageTimeoutMs = 5000,
    producerBuilder => producerBuilder.SetValueSerializer(new AppointmentBatchSerializer()));

builder.Services.AddSingleton<IAppointmentProducer, KafkaAppointmentProducer>();
builder.Services.AddHostedService<AppointmentGeneratorService>();

var app = builder.Build();

app.MapDefaultEndpoints();

app.Run();
