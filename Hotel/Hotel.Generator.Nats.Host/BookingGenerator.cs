using Bogus;
using Hotel.Application.Contracts.Bookings;

namespace Hotel.Generator.Nats.Host;

/// <summary>
/// Генерирует тестовые бронирования гостиницы
/// </summary>
public static class BookingGenerator
{
    private static readonly Faker _faker = new();

    /// <summary>
    /// Создаёт данные для одного бронирования
    /// </summary>
    /// <param name="clientIds">Идентификаторы тестовых клиентов</param>
    /// <param name="roomIds">Идентификаторы тестовых номеров</param>
    /// <returns>Данные сгенерированного бронирования</returns>
    public static CreateBookingDto Generate(IReadOnlyList<int> clientIds, IReadOnlyList<int> roomIds)
    {
        var clientId = _faker.PickRandom<int>(clientIds);
        var roomId = _faker.PickRandom<int>(roomIds);
        var checkInDate = DateOnly.FromDateTime(DateTime.Today).AddDays(_faker.Random.Int(1, 60));
        var daysCount = _faker.Random.Int(1, 7);

        return new CreateBookingDto(clientId, roomId, checkInDate, daysCount);
    }
}