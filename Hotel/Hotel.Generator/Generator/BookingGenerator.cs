using Bogus;
using Hotel.Application.Contracts.Bookings;

namespace Hotel.Generator.Generator;

/// <summary>
/// Генерирует тестовые бронирования гостиницы
/// </summary>
public static class BookingGenerator
{
    /// <summary>
    /// Создаёт данные для одного бронирования
    /// </summary>
    public static CreateBookingDto? Generate(IReadOnlyList<int> clientIds, IReadOnlyList<int> roomIds)
    {
        if (clientIds.Count == 0 || roomIds.Count == 0) return null;

        var faker = new Faker();
        var clientId = faker.PickRandom<int>(clientIds);
        var roomId = faker.PickRandom<int>(roomIds);
        var checkInDate = DateOnly.FromDateTime(DateTime.Today).AddDays(faker.Random.Int(1, 60));
        var daysCount = faker.Random.Int(1, 7);

        return new CreateBookingDto(clientId, roomId, checkInDate, daysCount);
    }
}