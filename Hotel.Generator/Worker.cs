using System.Text.Json;
using Bogus;
using Hotel.Contracts.Request;
using RabbitMQ.Client;

namespace Hotel.Generator;

/// <summary>
/// Генератор запросов на создание бронирований для отправки в RabbitMQ
/// </summary>
public sealed class Worker(
    IConnection connection,
    ILogger<Worker> logger) : BackgroundService
{
    private const string QueueName = "hotel-bookings";

    private readonly Faker<BookingRequest> _bookingFaker = new Faker<BookingRequest>()
        .RuleFor(b => b.DateArrival, f => f.Date.Soon(30).Date)
        .RuleFor(b => b.DayCount, f => f.Random.Int(1, 14))
        .RuleFor(b => b.ClientId, f => f.Random.Int(1, 10))
        .RuleFor(b => b.RoomId, f => f.Random.Int(1, 15));

    /// <summary>
    /// Выполнение фонового процесса генерации и отправки сообщений
    /// </summary>
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        IChannel? channel = null;

        while (!stoppingToken.IsCancellationRequested && channel is null)
        {
            try
            {
                channel = await connection.CreateChannelAsync(cancellationToken: stoppingToken);
                await channel.QueueDeclareAsync(
                    queue: QueueName,
                    durable: true,
                    exclusive: false,
                    autoDelete: false,
                    cancellationToken: stoppingToken);
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                logger.LogWarning(ex, "Failed to connect to RabbitMQ. Retrying in 5 seconds");
                await Task.Delay(TimeSpan.FromSeconds(5), stoppingToken);
            }
        }

        if (channel is null)
            return;

        await using (channel)
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                var request = _bookingFaker.Generate();
                var body = JsonSerializer.SerializeToUtf8Bytes(request);

                await channel.BasicPublishAsync(
                    exchange: string.Empty,
                    routingKey: QueueName,
                    body: body,
                    cancellationToken: stoppingToken);

                logger.LogInformation(
                    "Booking queued: ClientId = {ClientId}, RoomId = {RoomId}, DateArrival = {DateArrival:yyyy-MM-dd}, DayCount = {DayCount}",
                    request.ClientId,
                    request.RoomId,
                    request.DateArrival,
                    request.DayCount);

                await Task.Delay(TimeSpan.FromSeconds(5), stoppingToken);
            }
        }
    }
}
