namespace Hotel.Wasm.Api;

/// <summary>
/// Предоставляет методы для взаимодействия с API гостиницы
/// </summary>
public class HotelApiWrapper(HotelApiClient client)
{
    #region RoomTypes

    public async Task<IList<RoomTypeDto>> GetAllRoomTypesAsync(CancellationToken cancellationToken = default)
        => [.. await client.RoomTypesAllAsync(cancellationToken)];

    public Task<RoomTypeDto> GetRoomTypeAsync(int id, CancellationToken cancellationToken = default)
        => client.RoomTypesGETAsync(id, cancellationToken);

    public Task<RoomTypeDto> CreateRoomTypeAsync(CreateRoomTypeDto dto, CancellationToken cancellationToken = default)
        => client.RoomTypesPOSTAsync(dto, cancellationToken);

    public Task<RoomTypeDto> UpdateRoomTypeAsync(int id, CreateRoomTypeDto dto, CancellationToken cancellationToken = default)
        => client.RoomTypesPUTAsync(id, dto, cancellationToken);

    public Task DeleteRoomTypeAsync(int id, CancellationToken cancellationToken = default)
        => client.RoomTypesDELETEAsync(id, cancellationToken);

    #endregion

    #region Rooms

    public async Task<IList<RoomDto>> GetAllRoomsAsync(CancellationToken cancellationToken = default)
        => [.. await client.RoomsAllAsync(cancellationToken)];

    public Task<RoomDto> GetRoomAsync(int id, CancellationToken cancellationToken = default)
        => client.RoomsGETAsync(id, cancellationToken);

    public Task<RoomDto> CreateRoomAsync(CreateRoomDto dto, CancellationToken cancellationToken = default)
        => client.RoomsPOSTAsync(dto, cancellationToken);

    public Task<RoomDto> UpdateRoomAsync(int id, CreateRoomDto dto, CancellationToken cancellationToken = default)
        => client.RoomsPUTAsync(id, dto, cancellationToken);

    public Task DeleteRoomAsync(int id, CancellationToken cancellationToken = default)
        => client.RoomsDELETEAsync(id, cancellationToken);

    #endregion

    #region HotelClients

    public async Task<IList<HotelClientDto>> GetAllHotelClientsAsync(CancellationToken cancellationToken = default)
        => [.. await client.HotelClientsAllAsync(cancellationToken)];

    public Task<HotelClientDto> GetHotelClientAsync(int id, CancellationToken cancellationToken = default)
        => client.HotelClientsGETAsync(id, cancellationToken);

    public Task<HotelClientDto> CreateHotelClientAsync(CreateHotelClientDto dto, CancellationToken cancellationToken = default)
        => client.HotelClientsPOSTAsync(dto, cancellationToken);

    public Task<HotelClientDto> UpdateHotelClientAsync(int id, CreateHotelClientDto dto, CancellationToken cancellationToken = default)
        => client.HotelClientsPUTAsync(id, dto, cancellationToken);

    public Task DeleteHotelClientAsync(int id, CancellationToken cancellationToken = default)
        => client.HotelClientsDELETEAsync(id, cancellationToken);

    #endregion

    #region Bookings

    public async Task<IList<BookingDto>> GetAllBookingsAsync(CancellationToken cancellationToken = default)
        => [.. await client.BookingsAllAsync(cancellationToken)];

    public Task<BookingDto> GetBookingAsync(int id, CancellationToken cancellationToken = default)
        => client.BookingsGETAsync(id, cancellationToken);

    public Task<BookingDto> CreateBookingAsync(CreateBookingDto dto, CancellationToken cancellationToken = default)
        => client.BookingsPOSTAsync(dto, cancellationToken);

    public Task<BookingDto> UpdateBookingAsync(int id, CreateBookingDto dto, CancellationToken cancellationToken = default)
        => client.BookingsPUTAsync(id, dto, cancellationToken);

    public Task DeleteBookingAsync(int id, CancellationToken cancellationToken = default)
        => client.BookingsDELETEAsync(id, cancellationToken);

    #endregion

    #region Analytics

    public async Task<IList<BookingDto>> GetCurrentBookingsAsync(CancellationToken cancellationToken = default)
        => [.. await client.CurrentAsync(cancellationToken)];

    public async Task<IList<RoomBookingCountDto>> GetTopFiveMostBookedRoomsAsync(CancellationToken cancellationToken = default)
        => [.. await client.TopFiveMostBookedAsync(cancellationToken)];

    public async Task<IList<HotelClientStayCostDto>> GetTopFiveClientsByTotalStayCostAsync(CancellationToken cancellationToken = default)
        => [.. await client.TopFiveByTotalStayCostAsync(cancellationToken)];

    public async Task<IList<RoomBookingCountDto>> GetRoomBookingCountsAsync(CancellationToken cancellationToken = default)
        => [.. await client.BookingCountsAsync(cancellationToken)];

    public async Task<IList<HotelClientDto>> GetClientsByRoomCategoryAsync(int category, CancellationToken cancellationToken = default)
        => [.. await client.ByRoomCategoryAsync(category, cancellationToken)];

    public async Task<IList<BookingDto>> GetClientBookingsAsync(int id, CancellationToken cancellationToken = default)
        => [.. await client.BookingsAsync(id, cancellationToken)];

    public async Task<IList<BookingDto>> GetRoomBookingsAsync(int id, CancellationToken cancellationToken = default)
        => [.. await client.Bookings2Async(id, cancellationToken)];

    #endregion
}