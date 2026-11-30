using Microsoft.EntityFrameworkCore;
using Museum.Application.Data;
using Museum.Contracts;

namespace Museum.Application.Services;

/// <summary>
/// Выполняет аналитические запросы к данным музея.
/// </summary>
/// <param name="context">Контекст базы данных.</param>
public class MuseumAnalyticsService(MuseumDbContext context) : IMuseumAnalyticsService
{
    /// <summary>
    /// Возвращает пять выставок с наибольшим числом посетителей.
    /// </summary>
    public IReadOnlyList<ExhibitionVisitorsResponse> GetTopExhibitions()
    {
        return context.Exhibitions
            .Include(exhibition => exhibition.TourExhibitions)
                .ThenInclude(relation => relation.Tour)
                    .ThenInclude(tour => tour.Tickets)
            .AsNoTracking()
            .AsEnumerable()
            .Select(exhibition => new ExhibitionVisitorsResponse(
                exhibition.Id,
                exhibition.Name,
                exhibition.TourExhibitions
                    .SelectMany(relation => relation.Tour.Tickets)
                    .Select(ticket => ticket.VisitorId)
                    .Distinct()
                    .Count()
            ))
            .OrderByDescending(x => x.VisitorCount)
            .ThenBy(x => x.ExhibitionId)
            .Take(5)
            .ToArray();
    }

    /// <summary>
    /// Возвращает экскурсии с минимальным количеством участников.
    /// </summary>
    public IReadOnlyList<TourParticipantsResponse> GetMinParticipantTours()
    {
        var tours = context.Tours
            .Include(tour => tour.Tickets)
            .AsNoTracking()
            .AsEnumerable()
            .Select(tour => new TourParticipantsResponse(
                tour.Id,
                tour.Tickets
                    .Select(ticket => ticket.VisitorId)
                    .Distinct()
                    .Count()
            ))
            .ToArray();

        if (tours.Length == 0)
            return [];

        var minimum = tours.Min(x => x.ParticipantCount);

        return tours
            .Where(x => x.ParticipantCount == minimum)
            .OrderBy(x => x.TourId)
            .ToArray();
    }

    /// <summary>
    /// Возвращает статистику посещаемости по тематикам за период.
    /// </summary>
    /// <param name="periodStart">Дата начала периода.</param>
    /// <param name="periodEnd">Дата окончания периода.</param>
    public IReadOnlyList<ThemeAttendanceResponse> GetAttendanceByTheme(
        DateOnly periodStart,
        DateOnly periodEnd)
    {
        var daysCount = periodEnd.DayNumber - periodStart.DayNumber + 1;

        return context.Exhibitions
            .Include(exhibition => exhibition.TourExhibitions)
                .ThenInclude(relation => relation.Tour)
                    .ThenInclude(tour => tour.Tickets)
            .AsNoTracking()
            .AsEnumerable()
            .GroupBy(exhibition => exhibition.Theme)
            .OrderBy(group => group.Key)
            .Select(group =>
            {
                var tickets = group
                    .SelectMany(exhibition => exhibition.TourExhibitions)
                    .Where(relation =>
                    {
                        var date = DateOnly.FromDateTime(
                            relation.Tour.StartDateTime);

                        return date >= periodStart && date <= periodEnd;
                    })
                    .SelectMany(relation => relation.Tour.Tickets)
                    .DistinctBy(ticket => ticket.Id)
                    .ToArray();

                var visitorsByDay = tickets
                    .GroupBy(ticket => DateOnly.FromDateTime(
                        ticket.Tour.StartDateTime))
                    .ToDictionary(
                        day => day.Key,
                        day => day
                            .Select(ticket => ticket.VisitorId)
                            .Distinct()
                            .Count()
                    );

                var totalVisitors = tickets
                    .Select(ticket => ticket.VisitorId)
                    .Distinct()
                    .Count();

                var average = visitorsByDay.Values.Sum()
                    / (double)daysCount;

                var minimum = visitorsByDay.Count < daysCount
                    ? 0
                    : visitorsByDay.Values.Min();

                var maximum = visitorsByDay.Count == 0
                    ? 0
                    : visitorsByDay.Values.Max();

                return new ThemeAttendanceResponse(
                    group.Key,
                    totalVisitors,
                    tickets.Sum(ticket => ticket.Price),
                    average,
                    minimum,
                    maximum
                );
            })
            .ToArray();
    }

    /// <summary>
    /// Возвращает экскурсии в выбранном зале за период.
    /// </summary>
    /// <param name="hallNumber">Номер зала.</param>
    /// <param name="periodStart">Дата начала периода.</param>
    /// <param name="periodEnd">Дата окончания периода.</param>
    public IReadOnlyList<HallTourResponse> GetToursInHall(
        int hallNumber,
        DateOnly periodStart,
        DateOnly periodEnd)
    {
        return context.Tours
            .Include(tour => tour.TourExhibitions)
                .ThenInclude(relation => relation.Exhibition)
            .AsNoTracking()
            .AsEnumerable()
            .Where(tour =>
                DateOnly.FromDateTime(tour.StartDateTime) >= periodStart &&
                DateOnly.FromDateTime(tour.StartDateTime) <= periodEnd &&
                tour.TourExhibitions.Any(relation =>
                    relation.Exhibition.HallNumber == hallNumber))
            .OrderBy(tour => tour.StartDateTime)
            .ThenBy(tour => tour.Id)
            .Select(tour => new HallTourResponse(
                tour.Id,
                tour.StartDateTime,
                tour.Duration
            ))
            .ToArray();
    }

    /// <summary>
    /// Возвращает посетителей экскурсии в порядке ФИО.
    /// </summary>
    /// <param name="tourId">Идентификатор экскурсии.</param>
    public IReadOnlyList<TourVisitorResponse>? GetTourVisitors(int tourId)
    {
        if (!context.Tours.Any(tour => tour.Id == tourId))
            return null;

        return context.Tickets
            .Include(ticket => ticket.Visitor)
            .AsNoTracking()
            .Where(ticket => ticket.TourId == tourId)
            .AsEnumerable()
            .Select(ticket => ticket.Visitor)
            .DistinctBy(visitor => visitor.Id)
            .OrderBy(visitor => visitor.FullName, StringComparer.Ordinal)
            .Select(visitor => new TourVisitorResponse(
                visitor.Id,
                visitor.FullName,
                visitor.Phone,
                visitor.BirthDate
            ))
            .ToArray();
    }
}
