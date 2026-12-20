using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using FitnessClub.Contracts.Dtos.Edit;
using FitnessClub.Contracts.Dtos.Read;

namespace FitnessClub.Bookings.Consumer;

internal sealed class BookingMessageHandler(IHttpClientFactory clients, ILogger<BookingMessageHandler> logger)
{
    public async Task HandleAsync(string? payload, CancellationToken token)
    {
        var booking = JsonSerializer.Deserialize<BookingEditDto>(payload ?? "", JsonSerializerOptions.Web)
            ?? throw new JsonException("Отсутствуют данные бронирования.");
        using var client = clients.CreateClient("FitnessClubApi");
        using var response = await client.PostAsJsonAsync("api/bookings", booking, token);
        if (response.StatusCode == HttpStatusCode.Conflict && await ExistsAsync(client, booking, token))
        {
            logger.LogInformation("Бронь клиента {ClientId} на {Start} уже существует", booking.ClientId, booking.DateTime);
            return;
        }
        response.EnsureSuccessStatusCode();
        logger.LogInformation("Создана бронь клиента {ClientId} на {Start}", booking.ClientId, booking.DateTime);
    }

    private static async Task<bool> ExistsAsync(HttpClient client, BookingEditDto booking, CancellationToken token)
    {
        var route = FormattableString.Invariant(
            $"api/analytics/bookings?hallId={booking.HallId}&dateInMonth={booking.DateTime:yyyy-MM-dd}");
        var bookings = await client.GetFromJsonAsync<BookingDto[]>(route, token);
        return bookings?.Any(b => b.ClientId == booking.ClientId && b.TrainerId == booking.TrainerId &&
            b.HallId == booking.HallId && b.DateTime == booking.DateTime &&
            b.Duration == booking.Duration && b.IsTrial == booking.IsTrial) == true;
    }
}
