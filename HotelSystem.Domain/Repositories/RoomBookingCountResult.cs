namespace HotelSystem.Domain.Repositories;

/// <summary>
/// Результат подсчёта бронирований по номеру
/// </summary>
public record RoomBookingCountResult(int RoomNumber, int BookingCount);