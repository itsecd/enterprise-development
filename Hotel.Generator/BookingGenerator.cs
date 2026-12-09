using Bogus;
using Hotel.Application.Contracts.Booking;

namespace Hotel.Generator;

/// <summary>
/// Генератор случайных бронирований
/// </summary>
public class BookingGenerator
{
    /// <summary>
    /// Генерация count случайных броней
    /// </summary>
    /// <param name="clientIds">Идентификаторы клиентов</param>
    /// <param name="roomIds">Идентификаторы комнат</param>
    /// <param name="count">Колличество требуемых броней</param>
    /// <returns>Список сгенерированных бронирований</returns>
    public List<BookingCreateUpdateDto> Generate(
        IEnumerable<int> clientIds,
        IEnumerable<int> roomIds,
        int count
        )
    {
        var clients = clientIds.ToArray();
        var rooms = roomIds.ToArray();

        var faker = new Faker();
        var bookings = new List<BookingCreateUpdateDto>();

        for (var i = 0; i < count; i++)
        {
            bookings.Add(new BookingCreateUpdateDto(
                faker.PickRandom(clients),
                faker.PickRandom(rooms),
                faker.Date.FutureDateOnly(),
                faker.Random.UInt(1, 7)
            ));
        }

        return bookings;
    }
}