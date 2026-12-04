using Microsoft.EntityFrameworkCore;
using Museum.Application.Data;
using Museum.Contracts;
using Museum.Domain.Entities;

namespace Museum.Application.Repositories;

/// <summary>
/// Работает с экскурсиями в хранилище музея.
/// </summary>
/// <param name="context">Контекст базы данных.</param>
public class ToursRepository(MuseumDbContext context) : IToursRepository
{
    /// <summary>
    /// Возвращает все экскурсии.
    /// </summary>
    public IReadOnlyList<TourResponse> GetAll()
    {
        return context.Tours.Include(x => x.TourExhibitions).AsNoTracking()
            .OrderBy(x => x.Id).ToArray().Select(ToResponse).ToArray();
    }

    /// <summary>
    /// Возвращает экскурсию по идентификатору.
    /// </summary>
    /// <param name="id">Идентификатор записи.</param>
    public TourResponse? GetById(int id)
    {
        var tour = context.Tours.Include(x => x.TourExhibitions)
            .AsNoTracking().FirstOrDefault(x => x.Id == id);
        return tour is null ? null : ToResponse(tour);
    }

    /// <summary>
    /// Создаёт экскурсию.
    /// </summary>
    /// <param name="request">Данные запроса.</param>
    public TourResponse Create(TourRequest request)
    {
        var tour = new Tour
        {
            StartDateTime = request.StartDateTime,
            Duration = request.Duration
        };
        context.Tours.Add(tour);
        context.SaveChanges();
        return ToResponse(tour);
    }

    /// <summary>
    /// Изменяет существующую экскурсию.
    /// </summary>
    /// <param name="id">Идентификатор записи.</param>
    /// <param name="request">Данные запроса.</param>
    public bool Update(int id, TourRequest request)
    {
        var tour = context.Tours.FirstOrDefault(x => x.Id == id);
        if (tour is null) return false;
        tour.StartDateTime = request.StartDateTime;
        tour.Duration = request.Duration;
        context.SaveChanges();
        return true;
    }

    /// <summary>
    /// Удаляет экскурсию вместе с билетами и связями с выставками.
    /// </summary>
    /// <param name="id">Идентификатор записи.</param>
    public bool Delete(int id)
    {
        var tour = context.Tours.FirstOrDefault(x => x.Id == id);
        if (tour is null) return false;
        context.Tours.Remove(tour);
        context.SaveChanges();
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
