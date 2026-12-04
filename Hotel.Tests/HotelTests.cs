namespace Hotel.Tests;

/// <summary>
/// Юнит-тесты
/// </summary>
/// <param name="fixture"></param>
public class HotelTests(HotelFixture fixture) : IClassFixture<HotelFixture>
{
    /// <summary>
    /// Информация о клиентах, проживающих в номерах указанного типа
    /// </summary>
    [Fact]
    public void FindClientByRoomType()
    {
        // Arrange
        var selectedRoomTypeId = 6; // Id указанного типа комнаты
        ClientFullName[] expectedResult = [
            new ClientFullName("Сидоров", "Сидор", "Сидорович")
        ];
        // Act
        var result = fixture.Bookings
            .Where(booking => booking.Room.Type.Id == selectedRoomTypeId)
            .Select(booking => booking.Client)
            .DistinctBy(client => client.Id)
            .OrderBy(client => client.LastName, StringComparer.InvariantCulture)
            .ThenBy(client => client.FirstName, StringComparer.InvariantCulture)
            .ThenBy(client => client.Patronymic, StringComparer.InvariantCulture)
            .Select(client => new ClientFullName(client.LastName, client.FirstName, client.Patronymic))
            .ToList();
        // Assert
        Assert.Equal(expectedResult, result);
    }

    /// <summary>
    /// Информация о забронированных номерах
    /// </summary>
    [Fact]
    public void BookedRooms()
    {
        // Arrange
        var choosedDay = new DateTime(2024, 7, 5); // Выбранная для теста дата
        int[] expectedResult = [401, 402];
        // Act
        var result = fixture.Bookings
            .Where(booking => booking.ArrivalDate <= choosedDay && booking.ArrivalDate.AddDays(booking.DayNumber) >= choosedDay)
            .Select(booking => booking.Room.Number)
            .Distinct()
            .OrderBy(roomNumber => roomNumber)
            .ToList();
        // Assert
        Assert.Equal(expectedResult, result);
    }

    /// <summary>
    /// Топ-5 наиболее часто бронируемых номеров
    /// </summary>
    [Fact]
    public void Top5MostBookedRooms()
    {
        // Arrange
        int[] expectedResult = [401, 402, 403, 501, 502];
        // Act
        var result = fixture.Bookings
            .GroupBy(booking => booking.Room.Number)
            .OrderByDescending(group => group.Count())
            .ThenBy(group => group.Key)
            .Take(5)
            .Select(group => group.Key)
            .ToList();
        // Assert
        Assert.Equal(expectedResult, result);
    }

    /// <summary>
    /// Число бронирований для каждого номера
    /// </summary>
    [Fact]
    public void BookingsForEachRoom()
    {
        // Arrange
        int[] expectedResult = [1, 1, 0, 0, 1, 1, 1, 1, 0, 5, 4, 3, 3, 3, 0];
        // Act
        var result = fixture.Rooms
            .OrderBy(room => room.Number)
            .Select(room => fixture.Bookings.Count(booking => booking.Room.Id == room.Id))
            .ToList();
        // Assert
        Assert.Equal(expectedResult, result);
    }

    /// <summary>
    /// Топ-5 клиентов по суммарной стоимости проживания
    /// </summary>
    [Fact]
    public void Top5ClientsByTotalCostOfStaying()
    {
        // Arrange
        ClientFullName[] expectedResult = [
            new ClientFullName("Tanaka", "Hiroshi", null),
            new ClientFullName("Lee", "Michael", null),
            new ClientFullName("Garcia", "Carlos", null),
            new ClientFullName("Müller", "Hans", null),
            new ClientFullName("Dupont", "Pierre", null)
        ];
        // Act
        var result = fixture.Bookings
            .GroupBy(booking => booking.Client)
            .OrderByDescending(group => group.Sum(booking => booking.DayNumber * booking.Room.Type.Price))
            .ThenBy(group => group.Key.LastName, StringComparer.InvariantCulture)
            .ThenBy(group => group.Key.FirstName, StringComparer.InvariantCulture)
            .ThenBy(group => group.Key.Patronymic, StringComparer.InvariantCulture)
            .Take(5)
            .Select(group => new ClientFullName(
                group.Key.LastName,
                group.Key.FirstName,
                group.Key.Patronymic))
            .ToList();
        // Assert
        Assert.Equal(expectedResult, result);
    }
}
