using System.Text.Json;
using Hotel.Application.Interfaces;
using Hotel.Contracts.Request;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;

namespace Hotel.API.Infrastructure;

/// <summary>
/// Получатель запросов на создание бронирований из RabbitMQ
/// </summary>
public sealed class RabbitMqConsumer(
    IConnection connection,
    IServiceScopeFactory scopeFactory,
    ILogger<RabbitMqConsumer> logger) : BackgroundService
{
    private const string QueueName = "hotel-bookings";

    /// <summary>
    /// Выполнение фонового процесса чтения очереди
    /// </summary>
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        await using var channel = await connection.CreateChannelAsync(cancellationToken: stoppingToken);

        await channel.QueueDeclareAsync(
            queue: QueueName,
            durable: true,
            exclusive: false,
            autoDelete: false,
            cancellationToken: stoppingToken);

        var consumer = new AsyncEventingBasicConsumer(channel);

        consumer.ReceivedAsync += async (_, eventArgs) =>
        {
            try
            {
                var request = JsonSerializer.Deserialize<BookingRequest>(eventArgs.Body.Span);

                if (request is not null)
                {
                    using var scope = scopeFactory.CreateScope();
                    var bookingService = scope.ServiceProvider.GetRequiredService<IBookingService>();

                    var booking = await bookingService.CreateAsync(request);
                    logger.LogInformation(
                        "Booking saved to DB: ClientId = {ClientId}, RoomId = {RoomId}, DateArrival = {DateArrival:yyyy-MM-dd}, DayCount = {DayCount}",
                        booking.Client.Id,
                        booking.Room.Id,
                        booking.DateArrival,
                        booking.DayCount);
                }

                await channel.BasicAckAsync(eventArgs.DeliveryTag, multiple: false, cancellationToken: stoppingToken);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error processing message from RabbitMQ");
                await channel.BasicNackAsync(eventArgs.DeliveryTag, multiple: false, requeue: false, cancellationToken: stoppingToken);
            }
        };

        await channel.BasicConsumeAsync(
            queue: QueueName,
            autoAck: false,
            consumer: consumer,
            cancellationToken: stoppingToken);

        await Task.Delay(Timeout.Infinite, stoppingToken);
    }
}
