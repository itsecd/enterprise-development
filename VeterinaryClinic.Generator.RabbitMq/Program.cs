using VeterinaryClinic.Generator;
using VeterinaryClinic.Generator.RabbitMq;

var builder = WebApplication.CreateBuilder(args);
builder.AddRabbitMQClient("clinic-rabbitmq");

builder.Services.AddOptions<AppointmentGeneratorOptions>()
    .BindConfiguration("Generator")
    .Validate(x => x.PayloadLimit is > 0 and <= 10000,
        "Generator:PayloadLimit должен быть от 1 до 10000")
    .Validate(x => x.BatchSize > 0 && x.BatchSize <= x.PayloadLimit,
        "Generator:BatchSize должен быть положительным и не превышать PayloadLimit")
    .Validate(x => x.WaitTimeSeconds is >= 0 and <= 3600,
        "Generator:WaitTimeSeconds должен быть от 0 до 3600")
    .Validate(x => x.RoomNumbers is { Length: > 0 } && x.RoomNumbers.All(room => room > 0),
        "Generator:RoomNumbers должен содержать положительные номера кабинетов")
    .Validate(x => x.CompatiblePairs is { Length: > 0 } &&
        x.CompatiblePairs.All(pair => pair is not null && pair.PetId > 0 && pair.VeterinarianId > 0),
        "Generator:CompatiblePairs должен содержать допустимые идентификаторы")
    .ValidateOnStart();

builder.Services.AddSingleton<AppointmentGenerator>();
builder.Services.AddSingleton<IAppointmentPublisher, RabbitMqAppointmentPublisher>();
builder.Services.AddHostedService<AppointmentGeneratorService>();

var app = builder.Build();
app.MapGet("/", () => Results.Ok("Генератор приёмов"));
app.Run();
