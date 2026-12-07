using Microsoft.EntityFrameworkCore;
using Museum.Infrastructure.Data;
using Museum.Application.Repositories;
using Museum.Contracts;
using Museum.Domain.Entities;

namespace Museum.Infrastructure.Repositories;

/// <summary>
/// Работает с экскурсиями в хранилище музея.
/// </summary>
/// <param name="context">Контекст базы данных.</param>
public class ToursRepository(MuseumDbContext context) : IToursRepository
{
    /// <summary>
    /// Возвращает все экскурсии.
    /// </summary>
    public async Task<IReadOnlyList<TourResponse>> GetAllAsync()
    {
        return (await context.Tours.Include(x => x.TourExhibitions).AsNoTracking()
            .OrderBy(x => x.Id).ToArrayAsync()).Select(ToResponse).ToArray();
    }

    /// <summary>
    /// Возвращает экскурсию по идентификатору.
    /// </summary>
    /// <param name="id">Идентификатор записи.</param>
    public async Task<TourResponse?> GetByIdAsync(int id)
    {
        var tour = await context.Tours.Include(x => x.TourExhibitions)
            .AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
        return tour is null ? null : ToResponse(tour);
    }

    /// <summary>
    /// Создаёт экскурсию.
    /// </summary>
    /// <param name="request">Данные запроса.</param>
    public async Task<TourResponse> CreateAsync(TourRequest request)
    {
        var tour = new Tour
        {
            StartDateTime = request.StartDateTime,
            Duration = request.Duration
        };
        context.Tours.Add(tour);
        await context.SaveChangesAsync();
        return ToResponse(tour);
    }

    /// <summary>
    /// Изменяет существующую экскурсию.
    /// </summary>
    /// <param name="id">Идентификатор записи.</param>
    /// <param name="request">Данные запроса.</param>
    public async Task<bool> UpdateAsync(int id, TourRequest request)
    {
        var tour = await context.Tours.FirstOrDefaultAsync(x => x.Id == id);
        if (tour is null) return false;
        tour.StartDateTime = request.StartDateTime;
        tour.Duration = request.Duration;
        await context.SaveChangesAsync();
        return true;
    }

    /// <summary>
    /// Удаляет экскурсию вместе с билетами и связями с выставками.
    /// </summary>
    /// <param name="id">Идентификатор записи.</param>
    public async Task<bool> DeleteAsync(int id)
    {
        var tour = await context.Tours.FirstOrDefaultAsync(x => x.Id == id);
        if (tour is null) return false;
        context.Tours.Remove(tour);
        await context.SaveChangesAsync();
        return true;
    }

    /// <summary>
    /// Преобразует доменную сущность в ответ API.
    /// </summary>
    /// <param name="tour">Экскурсия.</param>
    private static TourResponse ToResponse(Tour tour) => new(
        tour.Id, tour.StartDateTime, tour.Duration,
        tour.TourExhibitions.Select(x => x.ExhibitionId).OrderBy(id => id).ToArray());
}
