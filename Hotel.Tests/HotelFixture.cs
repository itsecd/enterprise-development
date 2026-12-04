using Hotel.Domain.Entities;

namespace Hotel.Tests;

public class HotelFixture
{
    /// <summary>
    /// Список типов комнат
    /// </summary>
    public List<RoomType> RoomTypes { get; set; } = [];

    /// <summary>
    /// Список комнат
    /// </summary>
    public List<Room> Rooms { get; set; } = [];

    /// <summary>
    /// Список клиентов
    /// </summary>
    public List<Client> Clients { get; set; } = [];

    /// <summary>
    /// Список бронирований
    /// </summary>
    public List<Booking> Bookings { get; set; } = [];

    public HotelFixture()
    {
        // Типы комнат
        var type1 = new RoomType { Id = 1, Category = Domain.Enums.RoomCategory.Economy, Square = 10, BedNumber = 1, HasBathroom = false, Price = 1000 };
        var type2 = new RoomType { Id = 2, Category = Domain.Enums.RoomCategory.Economy, Square = 12, BedNumber = 1, HasBathroom = false, Price = 2000 };
        var type3 = new RoomType { Id = 3, Category = Domain.Enums.RoomCategory.Economy, Square = 14, BedNumber = 1, HasBathroom = false, Price = 2500 };
        var type4 = new RoomType { Id = 4, Category = Domain.Enums.RoomCategory.Standard, Square = 20, BedNumber = 2, HasBathroom = false, Price = 4000 };
        var type5 = new RoomType { Id = 5, Category = Domain.Enums.RoomCategory.Standard, Square = 22, BedNumber = 2, HasBathroom = false, Price = 4500 };
        var type6 = new RoomType { Id = 6, Category = Domain.Enums.RoomCategory.Standard, Square = 25, BedNumber = 2, HasBathroom = false, Price = 5000 };
        var type7 = new RoomType { Id = 7, Category = Domain.Enums.RoomCategory.Deluxe, Square = 30, BedNumber = 3, HasBathroom = true, Price = 8000 };
        var type8 = new RoomType { Id = 8, Category = Domain.Enums.RoomCategory.Deluxe, Square = 32, BedNumber = 3, HasBathroom = true, Price = 8500 };
        var type9 = new RoomType { Id = 9, Category = Domain.Enums.RoomCategory.Deluxe, Square = 35, BedNumber = 3, HasBathroom = true, Price = 9000 };
        var type10 = new RoomType { Id = 10, Category = Domain.Enums.RoomCategory.Suite, Square = 45, BedNumber = 4, HasBathroom = true, Price = 15000 };
        var type11 = new RoomType { Id = 11, Category = Domain.Enums.RoomCategory.Suite, Square = 48, BedNumber = 4, HasBathroom = true, Price = 18000 };
        var type12 = new RoomType { Id = 12, Category = Domain.Enums.RoomCategory.Suite, Square = 50, BedNumber = 4, HasBathroom = true, Price = 20000 };
        var type13 = new RoomType { Id = 13, Category = Domain.Enums.RoomCategory.Presidential, Square = 100, BedNumber = 5, HasBathroom = true, Price = 50000 };
        var type14 = new RoomType { Id = 14, Category = Domain.Enums.RoomCategory.Presidential, Square = 120, BedNumber = 5, HasBathroom = true, Price = 75000 };
        var type15 = new RoomType { Id = 15, Category = Domain.Enums.RoomCategory.Presidential, Square = 150, BedNumber = 5, HasBathroom = true, Price = 100000 };
        RoomTypes.AddRange([type1, type2, type3, type4, type5, type6, type7, type8, type9, type10, type11, type12, type13, type14, type15]);

        // Комнаты
        var room1 = new Room { Id = 1, Number = 101, Floor = 1, HasBalcony = false, Type = type1 };
        var room2 = new Room { Id = 2, Number = 102, Floor = 1, HasBalcony = false, Type = type2 };
        var room3 = new Room { Id = 3, Number = 103, Floor = 1, HasBalcony = false, Type = type3 };
        var room4 = new Room { Id = 4, Number = 201, Floor = 2, HasBalcony = false, Type = type4 };
        var room5 = new Room { Id = 5, Number = 202, Floor = 2, HasBalcony = false, Type = type5 };
        var room6 = new Room { Id = 6, Number = 203, Floor = 2, HasBalcony = false, Type = type6 };
        var room7 = new Room { Id = 7, Number = 301, Floor = 3, HasBalcony = false, Type = type7 };
        var room8 = new Room { Id = 8, Number = 302, Floor = 3, HasBalcony = false, Type = type8 };
        var room9 = new Room { Id = 9, Number = 303, Floor = 3, HasBalcony = false, Type = type9 };
        var room10 = new Room { Id = 10, Number = 401, Floor = 4, HasBalcony = true, Type = type10 };
        var room11 = new Room { Id = 11, Number = 402, Floor = 4, HasBalcony = true, Type = type11 };
        var room12 = new Room { Id = 12, Number = 403, Floor = 4, HasBalcony = true, Type = type12 };
        var room13 = new Room { Id = 13, Number = 501, Floor = 5, HasBalcony = true, Type = type13 };
        var room14 = new Room { Id = 14, Number = 502, Floor = 5, HasBalcony = true, Type = type14 };
        var room15 = new Room { Id = 15, Number = 503, Floor = 5, HasBalcony = true, Type = type15 };
        Rooms.AddRange([room1, room2, room3, room4, room5, room6, room7, room8, room9, room10, room11, room12, room13, room14, room15]);

        // Клиенты
        var client1 = new Client { Id = 1, PassportNumber = "1234567890", LastName = "Иванов", FirstName = "Иван", Patronymic = "Иванович", BirthDate = new DateTime(1990, 1, 1), Citizenship = "РФ" };
        var client2 = new Client { Id = 2, PassportNumber = "0987654321", LastName = "Петров", FirstName = "Петр", Patronymic = "Петрович", BirthDate = new DateTime(1985, 5, 15), Citizenship = "РФ" };
        var client3 = new Client { Id = 3, PassportNumber = "1122334455", LastName = "Сидоров", FirstName = "Сидор", Patronymic = "Сидорович", BirthDate = new DateTime(1995, 10, 20), Citizenship = "РФ" };
        var client4 = new Client { Id = 4, PassportNumber = "5544332211", LastName = "Козлов", FirstName = "Константин", Patronymic = "Константинович", BirthDate = new DateTime(1988, 3, 10), Citizenship = "РФ" };
        var client5 = new Client { Id = 5, PassportNumber = "AB123456", LastName = "Smith", FirstName = "John", BirthDate = new DateTime(1992, 7, 25), Citizenship = "USA" };
        var client6 = new Client { Id = 6, PassportNumber = "C01234567", LastName = "Müller", FirstName = "Hans", BirthDate = new DateTime(1980, 12, 5), Citizenship = "Germany" };
        var client7 = new Client { Id = 7, PassportNumber = "PA9876543", LastName = "Dupont", FirstName = "Pierre", BirthDate = new DateTime(1988, 3, 10), Citizenship = "France" };
        var client8 = new Client { Id = 8, PassportNumber = "YA7654321", LastName = "Garcia", FirstName = "Carlos", BirthDate = new DateTime(1992, 7, 25), Citizenship = "Spain" };
        var client9 = new Client { Id = 9, PassportNumber = "N4567890", LastName = "Tanaka", FirstName = "Hiroshi", BirthDate = new DateTime(1980, 12, 5), Citizenship = "Japan" };
        var client10 = new Client { Id = 10, PassportNumber = "K9876543", LastName = "Lee", FirstName = "Michael", BirthDate = new DateTime(1990, 8, 12), Citizenship = "Canada" };
        var client11 = new Client { Id = 11, PassportNumber = "4512789632", LastName = "Новикова", FirstName = "Анна", Patronymic = "Сергеевна", BirthDate = new DateTime(1997, 2, 18), Citizenship = "РФ" };
        var client12 = new Client { Id = 12, PassportNumber = "7812456390", LastName = "Васильев", FirstName = "Дмитрий", Patronymic = "Алексеевич", BirthDate = new DateTime(1987, 9, 3), Citizenship = "РФ" };
        var client13 = new Client { Id = 13, PassportNumber = "PZ453621", LastName = "Bernard", FirstName = "Julie", BirthDate = new DateTime(1994, 4, 22), Citizenship = "France" };
        var client14 = new Client { Id = 14, PassportNumber = "TX893214", LastName = "Brown", FirstName = "Emma", BirthDate = new DateTime(1991, 11, 9), Citizenship = "UK" };
        var client15 = new Client { Id = 15, PassportNumber = "JM6723451", LastName = "Kim", FirstName = "Jisoo", BirthDate = new DateTime(1996, 6, 30), Citizenship = "South Korea" };
        Clients.AddRange([client1, client2, client3, client4, client5, client6, client7, client8, client9, client10, client11, client12, client13, client14, client15]);

        // Бронирования
        var booking1 = new Booking { Id = 1, ArrivalDate = new DateTime(2024, 6, 1), DayNumber = 3, Client = client1, Room = room1 };
        var booking2 = new Booking { Id = 2, ArrivalDate = new DateTime(2024, 6, 5), DayNumber = 5, Client = client2, Room = room2 };
        var booking3 = new Booking { Id = 3, ArrivalDate = new DateTime(2024, 6, 10), DayNumber = 2, Client = client3, Room = room6 };
        var booking4 = new Booking { Id = 4, ArrivalDate = new DateTime(2024, 6, 15), DayNumber = 4, Client = client4, Room = room5 };
        var booking5 = new Booking { Id = 5, ArrivalDate = new DateTime(2024, 6, 20), DayNumber = 7, Client = client5, Room = room7 };
        var booking6 = new Booking { Id = 6, ArrivalDate = new DateTime(2024, 6, 25), DayNumber = 3, Client = client6, Room = room8 };
        var booking7 = new Booking { Id = 7, ArrivalDate = new DateTime(2024, 6, 30), DayNumber = 5, Client = client7, Room = room10 };
        var booking8 = new Booking { Id = 8, ArrivalDate = new DateTime(2024, 7, 5), DayNumber = 2, Client = client8, Room = room11 };
        var booking9 = new Booking { Id = 9, ArrivalDate = new DateTime(2024, 7, 10), DayNumber = 4, Client = client9, Room = room13 };
        var booking10 = new Booking { Id = 10, ArrivalDate = new DateTime(2024, 7, 15), DayNumber = 6, Client = client10, Room = room14 };
        var booking11 = new Booking { Id = 11, ArrivalDate = new DateTime(2024, 7, 20), DayNumber = 3, Client = client11, Room = room10 };
        var booking12 = new Booking { Id = 12, ArrivalDate = new DateTime(2024, 7, 25), DayNumber = 4, Client = client12, Room = room10 };
        var booking13 = new Booking { Id = 13, ArrivalDate = new DateTime(2024, 8, 1), DayNumber = 5, Client = client13, Room = room10 };
        var booking14 = new Booking { Id = 14, ArrivalDate = new DateTime(2024, 8, 10), DayNumber = 2, Client = client14, Room = room10 };
        var booking15 = new Booking { Id = 15, ArrivalDate = new DateTime(2024, 7, 22), DayNumber = 3, Client = client15, Room = room11 };
        var booking16 = new Booking { Id = 16, ArrivalDate = new DateTime(2024, 8, 5), DayNumber = 6, Client = client3, Room = room11 };
        var booking17 = new Booking { Id = 17, ArrivalDate = new DateTime(2024, 8, 12), DayNumber = 4, Client = client5, Room = room11 };
        var booking18 = new Booking { Id = 18, ArrivalDate = new DateTime(2024, 8, 15), DayNumber = 7, Client = client6, Room = room13 };
        var booking19 = new Booking { Id = 19, ArrivalDate = new DateTime(2024, 8, 20), DayNumber = 3, Client = client7, Room = room13 };
        var booking20 = new Booking { Id = 20, ArrivalDate = new DateTime(2024, 8, 22), DayNumber = 5, Client = client8, Room = room14 };
        var booking21 = new Booking { Id = 21, ArrivalDate = new DateTime(2024, 8, 25), DayNumber = 4, Client = client9, Room = room14 };
        var booking22 = new Booking { Id = 22, ArrivalDate = new DateTime(2024, 9, 1), DayNumber = 2, Client = client10, Room = room12 };
        var booking23 = new Booking { Id = 23, ArrivalDate = new DateTime(2024, 9, 5), DayNumber = 3, Client = client11, Room = room12 };
        var booking24 = new Booking { Id = 24, ArrivalDate = new DateTime(2024, 9, 10), DayNumber = 4, Client = client12, Room = room12 };
        Bookings.AddRange([booking1, booking2, booking3, booking4, booking5, booking6, booking7, booking8, booking9, booking10,
            booking11, booking12, booking13, booking14, booking15, booking16, booking17, booking18, booking19, booking20,
            booking21, booking22, booking23, booking24]);
    }
}
