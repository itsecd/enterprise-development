using Museum.Application.Repositories;
using Museum.Contracts;
using Museum.Domain.Data;
using Museum.Domain.Entities;

namespace Museum.Infrastructure.Repositories.InMemory;

/// <summary>
/// Работает со связями экскурсий и выставок в хранилище музея в памяти.
/// </summary>
/// <param name="context">Контекст музея.</param>
public class InMemoryTourExhibitionsRepository(MuseumContext context) : ITourExhibitionsRepository
{
    /// <inheritdoc />
    public Task<IReadOnlyList<TourExhibitionResponse>> GetAllAsync()
    {
        lock (context)
        {
            return Task.FromResult<IReadOnlyList<TourExhibitionResponse>>(
                context.TourExhibitions.OrderBy(x => x.TourId).ThenBy(x => x.ExhibitionId).Select(ToResponse).ToArray());
        }
    }

    /// <inheritdoc />
    public Task<TourExhibitionResponse?> GetByIdAsync(int tourId, int exhibitionId)
    {
        lock (context)
        {
            var relation = context.TourExhibitions.FirstOrDefault(x => x.TourId == tourId && x.ExhibitionId == exhibitionId);
            return Task.FromResult<TourExhibitionResponse?>(relation is null ? null : ToResponse(relation));
        }
    }

    /// <inheritdoc />
    public Task<(RepositoryChangeResult Status, TourExhibitionResponse? Response)> CreateAsync(TourExhibitionRequest request)
    {
        lock (context)
        {
            var tour = context.Tours.FirstOrDefault(x => x.Id == request.TourId);
            var exhibition = context.Exhibitions.FirstOrDefault(x => x.Id == request.ExhibitionId);
            if (tour is null || exhibition is null)
                return Task.FromResult<(RepositoryChangeResult Status, TourExhibitionResponse? Response)>((RepositoryChangeResult.InvalidReference, null));
            if (context.TourExhibitions.Any(x => x.TourId == request.TourId && x.ExhibitionId == request.ExhibitionId))
                return Task.FromResult<(RepositoryChangeResult Status, TourExhibitionResponse? Response)>((RepositoryChangeResult.Conflict, null));
            var relation = new TourExhibition
            {
                TourId = tour.Id,
                ExhibitionId = exhibition.Id,
                Tour = tour,
                Exhibition = exhibition
            };
            context.TourExhibitions.Add(relation);
            tour.TourExhibitions.Add(relation);
            exhibition.TourExhibitions.Add(relation);
            return Task.FromResult<(RepositoryChangeResult Status, TourExhibitionResponse? Response)>((RepositoryChangeResult.Success, ToResponse(relation)));
        }
    }

    /// <inheritdoc />
    public Task<RepositoryChangeResult> UpdateAsync(int tourId, int exhibitionId, TourExhibitionRequest request)
    {
        lock (context)
        {
            var relation = context.TourExhibitions.FirstOrDefault(x =>
                x.TourId == tourId && x.ExhibitionId == exhibitionId);
            if (relation is null) return Task.FromResult(RepositoryChangeResult.NotFound);
            var newTour = context.Tours.FirstOrDefault(x => x.Id == request.TourId);
            var newExhibition = context.Exhibitions.FirstOrDefault(x => x.Id == request.ExhibitionId);
            if (newTour is null || newExhibition is null) return Task.FromResult(RepositoryChangeResult.InvalidReference);
            if (context.TourExhibitions.Any(x => !ReferenceEquals(x, relation) &&
                x.TourId == request.TourId && x.ExhibitionId == request.ExhibitionId))
                return Task.FromResult(RepositoryChangeResult.Conflict);
            relation.Tour.TourExhibitions.Remove(relation);
            relation.Exhibition.TourExhibitions.Remove(relation);
            relation.TourId = newTour.Id;
            relation.ExhibitionId = newExhibition.Id;
            relation.Tour = newTour;
            relation.Exhibition = newExhibition;
            newTour.TourExhibitions.Add(relation);
            newExhibition.TourExhibitions.Add(relation);
            return Task.FromResult(RepositoryChangeResult.Success);
        }
    }

    /// <inheritdoc />
    public Task<bool> DeleteAsync(int tourId, int exhibitionId)
    {
        lock (context)
        {
            var relation = context.TourExhibitions.FirstOrDefault(x =>
                x.TourId == tourId && x.ExhibitionId == exhibitionId);
            if (relation is null) return Task.FromResult(false);
            relation.Tour.TourExhibitions.Remove(relation);
            relation.Exhibition.TourExhibitions.Remove(relation);
            context.TourExhibitions.Remove(relation);
            return Task.FromResult(true);
        }
    }

    /// <summary>
    /// Преобразует доменную сущность в ответ API.
    /// </summary>
    /// <param name="relation">Доменная сущность.</param>
    private static TourExhibitionResponse ToResponse(TourExhibition relation) => new(
        relation.TourId, relation.ExhibitionId);
}
