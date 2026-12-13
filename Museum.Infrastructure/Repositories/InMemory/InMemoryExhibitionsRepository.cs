using Museum.Application.Repositories;
using Museum.Contracts;
using Museum.Domain.Data;
using Museum.Domain.Entities;

namespace Museum.Infrastructure.Repositories.InMemory;

/// <summary>
/// Работает с выставками в хранилище музея в памяти.
/// </summary>
/// <param name="context">Контекст музея.</param>
public class InMemoryExhibitionsRepository(MuseumContext context) : IExhibitionsRepository
{
    /// <inheritdoc />
    public Task<IReadOnlyList<ExhibitionResponse>> GetAllAsync()
    {
        lock (context)
        {
            return Task.FromResult<IReadOnlyList<ExhibitionResponse>>(
                context.Exhibitions.OrderBy(x => x.Id).Select(ToResponse).ToArray());
        }
    }

    /// <inheritdoc />
    public Task<ExhibitionResponse?> GetByIdAsync(int id)
    {
        lock (context)
        {
            var exhibition = context.Exhibitions.FirstOrDefault(x => x.Id == id);
            return Task.FromResult<ExhibitionResponse?>(
                exhibition is null ? null : ToResponse(exhibition));
        }
    }

    /// <inheritdoc />
    public Task<ExhibitionResponse> CreateAsync(ExhibitionRequest request)
    {
        lock (context)
        {
            var nextId = context.Exhibitions.Count == 0 ? 1 : context.Exhibitions.Max(x => x.Id) + 1;
            var exhibition = new Exhibition
            {
                Id = nextId,
                Name = request.Name,
                Theme = request.Theme,
                HallNumber = request.HallNumber,
                StartDate = request.StartDate,
                EndDate = request.EndDate
            };
            context.Exhibitions.Add(exhibition);
            return Task.FromResult(ToResponse(exhibition));
        }
    }

    /// <inheritdoc />
    public Task<bool> UpdateAsync(int id, ExhibitionRequest request)
    {
        lock (context)
        {
            var exhibition = context.Exhibitions.FirstOrDefault(x => x.Id == id);
            if (exhibition is null) return Task.FromResult(false);
            exhibition.Name = request.Name;
            exhibition.Theme = request.Theme;
            exhibition.HallNumber = request.HallNumber;
            exhibition.StartDate = request.StartDate;
            exhibition.EndDate = request.EndDate;
            return Task.FromResult(true);
        }
    }

    /// <inheritdoc />
    public Task<bool> DeleteAsync(int id)
    {
        lock (context)
        {
            var exhibition = context.Exhibitions.FirstOrDefault(x => x.Id == id);
            if (exhibition is null) return Task.FromResult(false);
            foreach (var relation in context.TourExhibitions.Where(x => x.ExhibitionId == id).ToList())
            {
                relation.Tour.TourExhibitions.Remove(relation);
                context.TourExhibitions.Remove(relation);
                exhibition.TourExhibitions.Remove(relation);
            }
            context.Exhibitions.Remove(exhibition);
            return Task.FromResult(true);
        }
    }

    /// <summary>
    /// Преобразует доменную сущность в ответ API.
    /// </summary>
    /// <param name="exhibition">Выставка.</param>
    private static ExhibitionResponse ToResponse(Exhibition exhibition) => new(
        exhibition.Id, exhibition.Name, exhibition.Theme,
        exhibition.HallNumber, exhibition.StartDate, exhibition.EndDate);
}
