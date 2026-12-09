using Hotel.Application.Contracts.Booking;
using Hotel.Application.Contracts.Analytic;
using Hotel.Domain.Shared.Enums;

namespace Hotel.Application.Contracts;

/// <summary>
/// Интерфейс служды аналитической службы
/// </summary>
public interface IAnalyticsService
{
    /// <summary>
    /// Получить всех клиентов по категории номера
    /// </summary>
    /// <param name="category">категория номера</param>
    /// <param name="ct">Токен для отмены операции</param>
    /// <returns></returns>
    public Task<ClientsByRoomTypeDto> GetClientsByRoomTypeAsync(RoomCategory category, CancellationToken ct = default);
    
    /// <summary>
    /// Получение текущих бронирований
    /// </summary>
    /// <param name="ct">Токен для отмены операции</param>
    /// <returns>Бронирования</returns>
    public Task<IEnumerable<BookingResponseDto>> GetCurrentBookingsAsync(CancellationToken ct = default);
    
    /// <summary>
    /// 5 самых бронируемых номеров
    /// </summary>
    /// <param name="ct">Токен для отмены операции</param>
    /// <returns>5 номеров</returns>
    public Task<IEnumerable<RoomBookingCountDto>> GetTop5FrequentlyBookedRoomsAsync(CancellationToken ct = default);
    
    /// <summary>
    /// Получить номера и кол-во их броинрованя
    /// </summary>
    /// <param name="ct">Токен для отмены операции</param>
    /// <returns>Номера и кол-во броинрований</returns>
    public Task<IEnumerable<RoomBookingCountDto>> GetBookingCountForEachRoomAsync(CancellationToken ct = default);
    
    /// <summary>
    /// 5 самых дорогих клиентов
    /// </summary>
    /// <param name="ct">Токен для отмены операции</param>
    /// <returns>5 клиентов и их сумма трат</returns>
    public Task<IEnumerable<ClientTotalSpentDto>> GetTop5ClientsByTotalSpentAsync(CancellationToken ct = default);
}