using Grpc.Net.Client;
using Hotel.Application.Contracts.Protos;
using Hotel.Generator.Grpc.Host.Options;
using Microsoft.Extensions.Options;

namespace Hotel.Generator.Grpc.Host.Services;

/// <summary>
/// Сервис генерации и отправки броней в поток
/// </summary>
/// <param name="generator">Bogus-генератор</param>
/// <param name="logger">Логгер потока</param>
/// <param name="options">Параметры генератора</param>
public class BookingStreamingService(
        BookingGenerator generator,
        ILogger<BookingStreamingService> logger,
        IOptions<BookingStreamingOptions> options
        ) : BackgroundService
{
    /// <summary>
    /// Генерация броней и отправка в обработчик
    /// </summary>
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        logger.LogInformation("Generator started. Waiting for 5 seconds...");
        await Task.Delay(5000, stoppingToken);

        var apiUrl = Environment.GetEnvironmentVariable("services__apiservice__https__0")
                     ?? "http://localhost:5164";

        using var channel = GrpcChannel.ForAddress(apiUrl);
        var client = new BookingGeneratorService.BookingGeneratorServiceClient(channel);

        var clientIds = Enumerable.Range(1, 10);
        var roomIds = Enumerable.Range(1, 10);

        logger.LogInformation($"Generate {options.Value.BookingCount} bookings...");

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                var generatedBookings = generator.Generate(clientIds, roomIds, options.Value.BookingCount);

                logger.LogInformation("Starting streaming sending...");

                using var call = client.GenerateBookings(cancellationToken: stoppingToken);

                foreach (var bookingDto in generatedBookings)
                {
                    var request = new CreateBookingGrpcRequest
                    {
                        ClientId = bookingDto.ClientId ?? 0,
                        RoomId = bookingDto.RoomId ?? 0,
                        CheckInDate = bookingDto.CheckInDate?.ToString("yyyy-MM-dd") ?? "",
                        DaysOfStay = bookingDto.DaysOfStay ?? 0
                    };

                    await call.RequestStream.WriteAsync(request);
                    logger.LogInformation($"Sending booking for ClientId: {request.ClientId}");

                    await Task.Delay(options.Value.DelayMilliseconds, stoppingToken);
                }
                await call.RequestStream.CompleteAsync();

                var response = await call.ResponseAsync;
                logger.LogInformation($"Server responded: {response.Message}");
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error while streaming, waiting next iteration...");

            }
            logger.LogInformation($"Waiting {options.Value.DelaySeconds} seconds before next generation...");
            await Task.Delay(TimeSpan.FromSeconds(options.Value.DelaySeconds), stoppingToken);

        }
    }
}