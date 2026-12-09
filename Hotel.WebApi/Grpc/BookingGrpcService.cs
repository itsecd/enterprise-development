using Grpc.Core;
using Hotel.Application.Contracts.Booking;
using Hotel.Application.Contracts.Protos;

namespace Hotel.WebApi.Grpc;

/// <summary>
/// gRPC-сервис приема сгенерированных бронирований
/// </summary>
/// <param name="bookingService">Сервис бронирований</param>
/// <param name="logger">Логгер для ошибок</param>
public class BookingGrpcService(IBookingService bookingService,
    ILogger<BookingGrpcService> logger
    ) : BookingGeneratorService.BookingGeneratorServiceBase
{
    /// <summary>
    /// Чтение броней из потока и отпрвка их в ДБ
    /// </summary>
    /// <param name="requestStream">Поток броней</param>
    /// <param name="context">Контекст вызова gRPC</param>
    /// <returns>Кол-во обработанных записей</returns>
    public override async Task<BookingGenerationSummary> GenerateBookings(
        IAsyncStreamReader<CreateBookingGrpcRequest> requestStream,
        ServerCallContext context)
    {
        var count = 0;
        var errors = 0;

        await foreach (var request in requestStream.ReadAllAsync(context.CancellationToken))
        {
            try
            {
                var dto = new BookingCreateUpdateDto(
                    request.ClientId,
                    request.RoomId,
                    DateOnly.Parse(request.CheckInDate),
                    request.DaysOfStay
                );

                await bookingService.CreateAsync(dto, context.CancellationToken);
                count++;
            }
            catch(Exception ex) 
            {
                errors++;
                logger.LogWarning($"Fail to upload dto: {ex.Message}");
            }
        }

        return new BookingGenerationSummary
        {
            CreatedCount = count,
            Message = $"Added {count} bookings, skiped {errors}."
        };
    }
}