using Bogus;
using Museum.Contracts;
using Museum.Shared.Enums;

namespace Museum.Generator;

/// <summary>
/// Генерирует согласованные данные музея с помощью Bogus.
/// </summary>
public class MuseumDataGenerator
{
    private readonly Faker _faker = new("ru");

    /// <summary>
    /// Создаёт набор данных для выставки, экскурсии, посетителя и билета.
    /// </summary>
    public GeneratedMuseumData Generate()
    {
        var today = DateTime.Today;
        var tourDate = today.AddDays(_faker.Random.Int(1, 30));
        var theme = _faker.Random.Enum<ExhibitionTheme>();
        var ticketType = _faker.Random.Enum<TicketType>();

        var exhibition = new ExhibitionRequest
        {
            Name = GenerateExhibitionName(theme),
            Theme = theme,
            HallNumber = _faker.Random.Int(1, 5),
            StartDate = DateOnly.FromDateTime(tourDate.AddDays(-7)),
            EndDate = DateOnly.FromDateTime(tourDate.AddDays(14))
        };

        var tour = new TourRequest
        {
            StartDateTime = tourDate.AddHours(_faker.Random.Int(10, 16)),
            Duration = TimeSpan.FromMinutes(_faker.Random.Int(2, 6) * 30)
        };

        var visitor = new VisitorRequest
        {
            FullName = _faker.Name.FullName(),
            Phone = _faker.Phone.PhoneNumber("+7 (###) ###-##-##"),
            BirthDate = DateOnly.FromDateTime(today
                .AddYears(-_faker.Random.Int(18, 75))
                .AddDays(-_faker.Random.Int(0, 364)))
        };

        decimal ticketPrice = ticketType == TicketType.Adult
            ? _faker.Random.Int(300, 1000)
            : _faker.Random.Int(100, 250);

        return new GeneratedMuseumData(exhibition, tour, visitor, ticketType, ticketPrice);
    }

    private string GenerateExhibitionName(ExhibitionTheme theme) => theme switch
    {
        ExhibitionTheme.History => _faker.PickRandom("История города", "Страницы прошлого", "Историческое наследие"),
        ExhibitionTheme.Art => _faker.PickRandom("Мир живописи", "Искусство и время", "Галерея красок"),
        ExhibitionTheme.Archaeology => _faker.PickRandom("Тайны древности", "Археологические находки", "Следы цивилизаций"),
        ExhibitionTheme.Science => _faker.PickRandom("Мир науки", "История изобретений", "Научные открытия"),
        ExhibitionTheme.Ethnography => _faker.PickRandom("Культура народов", "Традиции и обычаи", "Народные ремёсла"),
        _ => throw new ArgumentOutOfRangeException(nameof(theme))
    };
}
