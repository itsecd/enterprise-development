using Museum.Application.Repositories;
using Museum.Contracts;
using Museum.Domain.Data;
using Museum.Domain.Entities;

namespace Museum.Infrastructure.Repositories.InMemory;

/// <summary>
/// Работает с экскурсиями в хранилище музея в памяти.
/// </summary>
/// <param name="context">Контекст музея.</param>
public class InMemoryToursRepository(MuseumContext context) : IToursRepository
{
    /// <inheritdoc />
    public Task<IReadOnlyList<TourResponse>> GetAllAsync()
    {
        lock (context)
        {
            return Task.FromResult<IReadOnlyList<TourResponse>>(
                context.Tours.OrderBy(x => x.Id).Select(ToResponse).ToArray());
        }
    }

    /// <inheritdoc />
    public Task<TourResponse?> GetByIdAsync(int id)
    {
        lock (context)
        {
            var tour = context.Tours.FirstOrDefault(x => x.Id == id);
            return Task.FromResult<TourResponse?>(tour is null ? null : ToResponse(tour));
        }
    }

    /// <inheritdoc />
    public Task<TourResponse> CreateAsync(TourRequest request)
    {
        lock (context)
        {
            var nextId = context.Tours.Count == 0 ? 1 : context.Tours.Max(x => x.Id) + 1;
            var tour = new Tour
            {
                Id = nextId,
                StartDateTime = request.StartDateTime,
                Duration = request.Duration
            };
            context.Tours.Add(tour);
            return Task.FromResult(ToResponse(tour));
        }
    }

    /// <inheritdoc />
    public Task<bool> UpdateAsync(int id, TourRequest request)
    {
        lock (context)
        {
            var tour = context.Tours.FirstOrDefault(x => x.Id == id);
            if (tour is null) return Task.FromResult(false);
            tour.StartDateTime = request.StartDateTime;
            tour.Duration = request.Duration;
            return Task.FromResult(true);
        }
    }

    /// <inheritdoc />
    public Task<bool> DeleteAsync(int id)
    {
        lock (context)
        {
            var tour = context.Tours.FirstOrDefault(x => x.Id == id);
            if (tour is null) return Task.FromResult(false);
            foreach (var ticket in tour.Tickets.ToList())
            {
                ticket.Visitor.Tickets.Remove(ticket);
                tour.Tickets.Remove(ticket);
                context.Tickets.Remove(ticket);
            }
            foreach (var relation in tour.TourExhibitions.ToList())
            {
                relation.Exhibition.TourExhibitions.Remove(relation);
                tour.TourExhibitions.Remove(relation);
                context.TourExhibitions.Remove(relation);
            }
            context.Tours.Remove(tour);
            return Task.FromResult(true);
        }
    }

    /// <summary>
    /// Преобразует доменную сущность в ответ API.
    /// </summary>
    /// <param name="tour">Доменная сущность.</param>
    private static TourResponse ToResponse(Tour tour) => new(
        tour.Id, tour.StartDateTime, tour.Duration,
        tour.TourExhibitions.Select(x => x.ExhibitionId).OrderBy(id => id).ToArray());
}
