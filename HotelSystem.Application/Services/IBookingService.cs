
using HotelSystem.Application.Contracts.Bookings;

namespace HotelSystem.Application.Services;

/// <summary>
/// Определяет операции для работы с бронированиями
/// </summary>
public interface IBookingService : ICrudService<BookingRequest, BookingResponse>
{
    public Task<List<BookingResponse>?> GetByClientIdAsync(int clientId);

    public Task<List<BookingResponse>?> GetByRoomIdAsync(int roomId);
}
