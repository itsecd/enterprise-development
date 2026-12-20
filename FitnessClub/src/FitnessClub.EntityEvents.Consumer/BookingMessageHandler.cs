using System.ComponentModel.DataAnnotations;
using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Confluent.Kafka;
using FitnessClub.Contracts.Dtos.Edit;
using FitnessClub.Contracts.Dtos.Read;
using FitnessClub.Contracts.Messaging;
using Microsoft.Extensions.Caching.Memory;

namespace FitnessClub.EntityEvents.Consumer;

internal sealed class BookingMessageHandler(IHttpClientFactory clients, ILogger<BookingMessageHandler> logger) : IDisposable
{
    private readonly MemoryCache _processed = new(new MemoryCacheOptions { SizeLimit = 4096 });

    public async ValueTask HandleAsync(Message<string, string> message, CancellationToken token)
    {
        if (string.IsNullOrWhiteSpace(message.Value))
            throw new JsonException("Пустое сообщение Kafka.");

        if (message.Headers?.TryGetLastBytes("event-type", out _) == true)
        {
            var previous = JsonSerializer.Deserialize<EntityChangedEvent<BookingDto>>(
                message.Value, JsonSerializerOptions.Web);
            if (previous?.EventType is "BookingCreated" or "BookingUpdated" or "BookingDeleted" or "BookingGenerated")
            {
                logger.LogInformation("Пропущено архивное событие {EventType}", previous.EventType);
                return;
            }
        }

        var booking = JsonSerializer.Deserialize<BookingEditDto>(message.Value, JsonSerializerOptions.Web)
            ?? throw new JsonException("Отсутствуют данные бронирования.");
        Validator.ValidateObject(booking, new ValidationContext(booking), validateAllProperties: true);

        if (!string.IsNullOrWhiteSpace(message.Key) &&
            _processed.TryGetValue(message.Key, out BookingEditDto? previousBooking))
        {
            if (previousBooking != booking)
                throw new InvalidDataException("С этим ключом уже обработана другая заявка.");
            return;
        }

        using var client = clients.CreateClient("FitnessClubApi");
        using var response = await client.PostAsJsonAsync("api/bookings", booking, token);
        if (response.StatusCode == HttpStatusCode.Conflict)
        {
            if (!await ExistsAsync(client, booking, token))
                throw new InvalidDataException("API вернул 409. Время занято другой тренировкой.");
        }
        else
        {
            response.EnsureSuccessStatusCode();
        }

        if (!string.IsNullOrWhiteSpace(message.Key))
            _processed.Set(message.Key, booking, new MemoryCacheEntryOptions().SetSize(1));
        logger.LogInformation("Подтверждена бронь клиента {ClientId} на {Start}", booking.ClientId, booking.DateTime);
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

    public void Dispose() => _processed.Dispose();
}
