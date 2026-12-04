using Museum.Application.Mapping;
using Museum.Contracts.Dto;
using Museum.Contracts.Interfaces;
using Museum.Domain.Interfaces;

namespace Museum.Application.Services;

/// <summary>Выполняет аналитические запросы по выставкам, экскурсиям и посетителям</summary>
public sealed class AnalyticsService(
    ITourRepository tourRepository,
    ITicketRepository ticketRepository) : IAnalyticsService
{
    /// <summary>Возвращает пять выставок с наибольшим количеством посетителей</summary>
    public async Task<IReadOnlyList<TopExhibitionDto>> GetTopExhibitionsAsync()
    {
        var tickets = await ticketRepository.GetAllAsync();

        return tickets
            .SelectMany(ticket => ticket.Tour.Exhibitions)
            .GroupBy(exhibition => exhibition.Id)
            .Select(group => new TopExhibitionDto
            {
                Exhibition = ExhibitionMapper.ToDto(group.First()),
                VisitorCount = group.Count()
            })
            .OrderByDescending(item => item.VisitorCount)
            .Take(5)
            .ToList();
    }

    /// <summary>Возвращает экскурсии с наименьшим количеством участников, включая экскурсии без билетов</summary>
    public async Task<IReadOnlyList<TourWithVisitorCountDto>> GetToursWithMinVisitorsAsync()
    {
        var tours = await tourRepository.GetAllAsync();

        if (tours.Count == 0)
            return [];

        var tickets = await ticketRepository.GetAllAsync();

        var ticketCounts = tickets
            .GroupBy(ticket => ticket.Tour.Id)
            .ToDictionary(group => group.Key, group => group.Count());

        var toursWithCounts = tours
            .Select(tour => new
            {
                Tour = tour,
                VisitorCount = ticketCounts.GetValueOrDefault(tour.Id)
            })
            .ToList();

        var minVisitorCount = toursWithCounts.Min(item => item.VisitorCount);

        return toursWithCounts
            .Where(item => item.VisitorCount == minVisitorCount)
            .Select(item => new TourWithVisitorCountDto
            {
                Tour = TourMapper.ToDto(item.Tour),
                VisitorCount = item.VisitorCount
            })
            .ToList();
    }

    /// <summary>Формирует сводку посещаемости и выручки по темам выставок за период</summary>
    public async Task<IReadOnlyList<AttendanceSummaryDto>> GetAttendanceSummaryAsync(
        DateTime from,
        DateTime to)
    {
        var tickets = await ticketRepository.GetAllAsync();

        var entries = tickets
            .Where(ticket => ticket.Tour.Date >= from && ticket.Tour.Date <= to)
            .SelectMany(ticket => ticket.Tour.Exhibitions.Select(exhibition => new
            {
                exhibition.Theme,
                VisitDate = ticket.Tour.Date.Date,
                ticket.Price
            }));

        return entries
            .GroupBy(entry => entry.Theme)
            .Select(group =>
            {
                var dailyCounts = group
                    .GroupBy(entry => entry.VisitDate)
                    .Select(day => day.Count())
                    .ToList();

                return new AttendanceSummaryDto
                {
                    Theme = group.Key,
                    TotalVisitors = group.Count(),
                    TotalPrice = group.Sum(entry => entry.Price),
                    AverageVisitorsPerDay = dailyCounts.Count == 0 ? 0 : dailyCounts.Average(),
                    MinVisitorsPerDay = dailyCounts.Count == 0 ? 0 : dailyCounts.Min(),
                    MaxVisitorsPerDay = dailyCounts.Count == 0 ? 0 : dailyCounts.Max()
                };
            })
            .ToList();
    }

    /// <summary>Возвращает экскурсии в выбранном зале за указанный период</summary>
    public async Task<IReadOnlyList<TourDto>> GetToursInHallAsync(
        int hall,
        DateTime from,
        DateTime to)
    {
        var tours = await tourRepository.GetAllAsync();

        return tours
            .Where(tour =>
                tour.Date >= from &&
                tour.Date <= to &&
                tour.Exhibitions.Any(exhibition => exhibition.HallNumber == hall))
            .Select(TourMapper.ToDto)
            .ToList();
    }

    /// <summary>Возвращает отсортированный по имени список посетителей выбранной экскурсии</summary>
    public async Task<IReadOnlyList<VisitorDto>?> GetVisitorsByTourAsync(int tourId)
    {
        var tour = await tourRepository.GetByIdAsync(tourId);

        if (tour is null)
            return null;

        var tickets = await ticketRepository.GetAllAsync();

        return tickets
            .Where(ticket => ticket.Tour.Id == tourId)
            .Select(ticket => VisitorMapper.ToDto(ticket.Visitor))
            .OrderBy(visitor => visitor.FullName)
            .ToList();
    }
}
