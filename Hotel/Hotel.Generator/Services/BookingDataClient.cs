using System.Net.Http.Json;
using Hotel.Application.Contracts.HotelClients;
using Hotel.Application.Contracts.Rooms;

namespace Hotel.Generator.Services;

/// <summary>
/// Получает из API данные, необходимые для генерации бронирований
/// </summary>
public class BookingDataClient(HttpClient httpClient)
{
    /// <summary>
    /// Получает идентификаторы существующих клиентов и номеров
    /// </summary>
    public async Task<(IReadOnlyList<int> ClientIds, IReadOnlyList<int> RoomIds)> GetIdsAsync(CancellationToken cancellationToken)
    {
        var clients = await httpClient.GetFromJsonAsync<HotelClientDto[]>("api/HotelClients", cancellationToken);
        var rooms = await httpClient.GetFromJsonAsync<RoomDto[]>("api/Rooms", cancellationToken);

        return (
            clients?.Select(client => client.Id).ToArray() ?? [],
            rooms?.Select(room => room.Id).ToArray() ?? []);
    }
}