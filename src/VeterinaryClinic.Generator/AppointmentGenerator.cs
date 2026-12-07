using System.Globalization;
using System.Text.Json;
using Bogus;
using Microsoft.Extensions.Options;
using RabbitMQ.Client;
using RabbitMQ.Client.Exceptions;
using VeterinaryClinic.Contracts.Appointments;

namespace VeterinaryClinic.Generator;

internal class AppointmentGenerator(
    IOptions<GeneratorOptions> options,
    IHostApplicationLifetime lifetime,
    ILogger<AppointmentGenerator> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var settings = options.Value;
        var remaining = settings.Count;
        var faker = CreateFaker(settings.PetIds, settings.VeterinarianIds);
        var factory = new ConnectionFactory
        {
            Uri = new Uri(settings.ConnectionString),
            AutomaticRecoveryEnabled = false
        };
        var channelOptions = new CreateChannelOptions(
            publisherConfirmationsEnabled: true, publisherConfirmationTrackingEnabled: true);
        var properties = new BasicProperties { ContentType = "application/json", Persistent = true };
        var interval = TimeSpan.FromSeconds(settings.IntervalSeconds);

        AppointmentRequest? pending = null;
        while (remaining > 0 && !stoppingToken.IsCancellationRequested)
        {
            try
            {
                await using var connection = await factory.CreateConnectionAsync(stoppingToken);
                await using var channel = await connection.CreateChannelAsync(channelOptions, stoppingToken);
                await channel.QueueDeclareAsync(AppointmentQueue.Name, durable: true, exclusive: false,
                    autoDelete: false, cancellationToken: stoppingToken);

                while (remaining > 0 && !stoppingToken.IsCancellationRequested)
                {
                    var request = pending ??= faker.Generate();
                    var body = JsonSerializer.SerializeToUtf8Bytes(request, JsonSerializerOptions.Web);
                    await channel.BasicPublishAsync(exchange: string.Empty, routingKey: AppointmentQueue.Name,
                        mandatory: true, basicProperties: properties, body: body, cancellationToken: stoppingToken);
                    pending = null;
                    remaining--;
                    logger.LogInformation("Отправлен приём на {StartsAt} в кабинете {RoomNumber}.",
                        request.StartsAt, request.RoomNumber);
                    if (remaining > 0)
                    {
                        await Task.Delay(interval, stoppingToken);
                    }
                }
            }
            catch (Exception ex) when (ex is BrokerUnreachableException or OperationInterruptedException
                or IOException or TimeoutException or PublishException)
            {
                logger.LogWarning(ex, "Не удалось отправить приём в RabbitMQ. Повтор через 5 секунд.");
                await Task.Delay(TimeSpan.FromSeconds(5), stoppingToken);
            }
        }
        if (remaining == 0)
        {
            lifetime.StopApplication();
        }
    }

    private static Faker<AppointmentRequest> CreateFaker(int[] petIds, int[] veterinarianIds) =>
        new Faker<AppointmentRequest>().CustomInstantiator(data => new AppointmentRequest
        {
            PetId = data.PickRandom(petIds),
            VeterinarianId = data.PickRandom(veterinarianIds),
            StartsAt = GetAppointmentTime(data),
            RoomNumber = data.Random.Int(101, 109).ToString(CultureInfo.InvariantCulture),
            IsFollowUp = data.Random.Bool()
        });

    private static DateTime GetAppointmentTime(Faker data)
    {
        var today = DateTime.Today;
        var value = data.Date.Between(today.AddDays(1), today.AddDays(31));
        return DateTime.SpecifyKind(value.AddTicks(-(value.Ticks % TimeSpan.TicksPerMicrosecond)),
            DateTimeKind.Unspecified);
    }
}
