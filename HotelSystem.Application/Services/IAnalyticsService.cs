
using HotelSystem.Application.Contracts.Analytics;
using HotelSystem.Application.Contracts.Clients;
using HotelSystem.Application.Contracts.Rooms;
using HotelSystem.Domain.Shared.Enums;

namespace HotelSystem.Application.Services;

/// <summary>
/// Определяет аналитические операции с данными гостиницы
/// </summary>
public interface IAnalyticsService
{
    public Task<List<ClientResponse>> GetClientsByRoomCategoryAsync(
        RoomCategory roomCategory);

    public Task<List<RoomResponse>> GetCurrentlyBookedRoomsAsync();

    public Task<List<TopBookedRoomResponse>> GetTop5MostFrequentlyBookedRoomsAsync();

    public Task<List<RoomBookingCountResponse>> GetBookingCountForEachRoomAsync();

    public Task<List<TopClientByCostResponse>> GetTop5ClientsByTotalCostAsync();
}
