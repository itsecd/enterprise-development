using System.Net.Http.Json;
using System.Text.Json;
using BeautySalon.Contracts.Appointments;
using Bogus;
using Microsoft.Extensions.Options;
using NATS.Client.Core;
using NATS.Client.JetStream;
using NATS.Client.Serializers.Json;
using NATS.Net;

namespace BeautySalon.Generator;

internal sealed class AppointmentGenerator(
    HttpClient api,
    INatsClient nats,
    IOptions<GeneratorOptions> options,
    IHostApplicationLifetime lifetime,
    ILogger<AppointmentGenerator> logger) : BackgroundService
{
    private static readonly NatsJsonSerializer<GeneratedAppointment> _serializer = new(new JsonSerializerOptions(JsonSerializerDefaults.Web));

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var lists = await Task.WhenAll(
            GetIdsAsync("/api/customers", stoppingToken),
            GetIdsAsync("/api/specialists", stoppingToken),
            GetIdsAsync("/api/services", stoppingToken));

        var (customerIds, specialistIds, serviceIds) = (lists[0], lists[1], lists[2]);
        var jetStream = nats.CreateJetStreamContext();
        var faker = new Faker("ru");
        var firstDay = DateTime.Today.AddDays(1);
        var count = options.Value.AppointmentCount;

        for (var index = 0; index < count; index++)
        {
            var message = new GeneratedAppointment(Guid.NewGuid(), new SaveAppointmentRequest
            {
                CustomerId = faker.PickRandom(customerIds),
                SpecialistId = faker.PickRandom(specialistIds),
                ServiceId = faker.PickRandom(serviceIds),
                AppointmentDateTime = firstDay.AddDays(index).AddHours(faker.Random.Int(9, 17)),
                IsRegularCustomer = faker.Random.Bool()
            });

            var ack = await jetStream.PublishAsync(
                GeneratedAppointment.Subject,
                message,
                serializer: _serializer,
                opts: new NatsJSPubOpts
                {
                    MsgId = message.MessageId.ToString("N"),
                    RetryAttempts = 10,
                    RetryWaitBetweenAttempts = TimeSpan.FromSeconds(2)
                },
                cancellationToken: stoppingToken);

            ack.EnsureSuccess();
            logger.LogInformation("Отправлена запись {MessageId} на {Start}", message.MessageId, message.Appointment.AppointmentDateTime);
        }

        logger.LogInformation("Генерация завершена. Отправлено записей {Count}", count);
        lifetime.StopApplication();
    }

    private async Task<int[]> GetIdsAsync(string route, CancellationToken cancellationToken)
    {
        var rows = await api.GetFromJsonAsync<ResourceId[]>(route, cancellationToken);
        var ids = rows?.Select(row => row.Id).Where(id => id > 0).ToArray();
        return ids is { Length: > 0 }
            ? ids
            : throw new InvalidOperationException($"В справочнике {route} нет данных для генерации записей");
    }

    private sealed record ResourceId(int Id);
}
