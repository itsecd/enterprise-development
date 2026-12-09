namespace Hotel.Application.Contracts.Analytic;

/// <summary>
/// DTO номера и кол-ва его бронирований
/// </summary>
/// <param name="RoomId">Id номера</param>
/// <param name="RoomNumber">Номер комнаты</param>
/// <param name="BookingCount">Кол-во бронирований</param>
public record RoomBookingCountDto(
    int RoomId,
    uint RoomNumber,
    int BookingCount
);