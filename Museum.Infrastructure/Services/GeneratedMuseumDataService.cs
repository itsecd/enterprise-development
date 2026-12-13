using Museum.Contracts;
using Museum.Domain.Entities;
using Museum.Infrastructure.Data;

namespace Museum.Infrastructure.Services;

/// <summary>
/// Сохраняет связанный набор данных, полученный от генератора.
/// </summary>
/// <param name="context">Контекст базы данных музея.</param>
public class GeneratedMuseumDataService(MuseumDbContext context)
{
    /// <summary>
    /// Проверяет контракт и сохраняет все связанные сущности одной операцией.
    /// </summary>
    /// <param name="data">Полученный набор данных.</param>
    /// <param name="cancellationToken">Токен отмены операции.</param>
    public async Task SaveAsync(GeneratedMuseumData data, CancellationToken cancellationToken)
    {
        Validate(data);

        var exhibition = new Exhibition
        {
            Name = data.Exhibition.Name,
            Theme = data.Exhibition.Theme,
            HallNumber = data.Exhibition.HallNumber,
            StartDate = data.Exhibition.StartDate,
            EndDate = data.Exhibition.EndDate
        };
        var tour = new Tour
        {
            StartDateTime = data.Tour.StartDateTime,
            Duration = data.Tour.Duration
        };
        var visitor = new Visitor
        {
            FullName = data.Visitor.FullName,
            Phone = data.Visitor.Phone,
            BirthDate = data.Visitor.BirthDate
        };
        var ticket = new Ticket
        {
            Tour = tour,
            Visitor = visitor,
            Type = data.TicketType,
            Price = data.TicketPrice
        };
        var relation = new TourExhibition
        {
            Tour = tour,
            Exhibition = exhibition
        };

        context.AddRange(exhibition, tour, visitor, ticket, relation);
        await context.SaveChangesAsync(cancellationToken);
    }

    private static void Validate(GeneratedMuseumData data)
    {
        if (data.Exhibition is null || data.Tour is null || data.Visitor is null)
            throw new InvalidDataException("Отсутствуют обязательные данные музея.");

        var exhibition = data.Exhibition;
        var tour = data.Tour;
        var visitor = data.Visitor;
        var tourDate = DateOnly.FromDateTime(tour.StartDateTime);

        if (string.IsNullOrWhiteSpace(exhibition.Name) ||
            !Enum.IsDefined(exhibition.Theme) || exhibition.HallNumber <= 0 ||
            exhibition.StartDate == default || exhibition.EndDate < exhibition.StartDate ||
            tour.StartDateTime == default || tour.Duration <= TimeSpan.Zero ||
            tourDate < exhibition.StartDate || tourDate > exhibition.EndDate ||
            string.IsNullOrWhiteSpace(visitor.FullName) || string.IsNullOrWhiteSpace(visitor.Phone) ||
            visitor.BirthDate == default || visitor.BirthDate > DateOnly.FromDateTime(DateTime.Today) ||
            !Enum.IsDefined(data.TicketType) || data.TicketPrice < 0 ||
            data.TicketPrice > 9999999999999999.99m)
        {
            throw new InvalidDataException("Получен некорректный набор данных музея.");
        }
    }
}
