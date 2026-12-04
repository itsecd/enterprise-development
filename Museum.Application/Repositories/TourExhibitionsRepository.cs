using Microsoft.EntityFrameworkCore;
using Museum.Application.Data;
using Museum.Contracts;
using Museum.Domain.Entities;

namespace Museum.Application.Repositories;

/// <summary>
/// Работает со связями экскурсий и выставок в хранилище музея.
/// </summary>
/// <param name="context">Контекст базы данных.</param>
public class TourExhibitionsRepository(MuseumDbContext context) : ITourExhibitionsRepository
{
    /// <summary>
    /// Возвращает все связи экскурсий и выставок.
    /// </summary>
    public IReadOnlyList<TourExhibitionResponse> GetAll()
    {
        return context.TourExhibitions.AsNoTracking().OrderBy(x => x.TourId)
            .ThenBy(x => x.ExhibitionId).ToArray().Select(ToResponse).ToArray();
    }

    /// <summary>
    /// Возвращает связь по составному ключу.
    /// </summary>
    /// <param name="tourId">Идентификатор экскурсии.</param>
    /// <param name="exhibitionId">Идентификатор выставки.</param>
    public TourExhibitionResponse? GetById(int tourId, int exhibitionId)
    {
        var relation = context.TourExhibitions.AsNoTracking().FirstOrDefault(x =>
            x.TourId == tourId && x.ExhibitionId == exhibitionId);
        return relation is null ? null : ToResponse(relation);
    }

    /// <summary>
    /// Создаёт связь между экскурсией и выставкой.
    /// </summary>
    /// <param name="request">Данные запроса.</param>
    public (RepositoryChangeResult Status, TourExhibitionResponse? Response) Create(TourExhibitionRequest request)
    {
        var tour = context.Tours.Find(request.TourId);
        var exhibition = context.Exhibitions.Find(request.ExhibitionId);
        if (tour is null || exhibition is null) return (RepositoryChangeResult.InvalidReference, null);
        if (context.TourExhibitions.Any(x => x.TourId == request.TourId && x.ExhibitionId == request.ExhibitionId))
            return (RepositoryChangeResult.Conflict, null);
        var relation = new TourExhibition
        {
            TourId = tour.Id,
            ExhibitionId = exhibition.Id,
            Tour = tour,
            Exhibition = exhibition
        };
        context.TourExhibitions.Add(relation);
        context.SaveChanges();
        return (RepositoryChangeResult.Success, ToResponse(relation));
    }

    /// <summary>
    /// Изменяет связь с проверкой дублирования.
    /// </summary>
    /// <param name="tourId">Идентификатор экскурсии.</param>
    /// <param name="exhibitionId">Идентификатор выставки.</param>
    /// <param name="request">Данные запроса.</param>
    public RepositoryChangeResult Update(int tourId, int exhibitionId, TourExhibitionRequest request)
    {
        var relation = context.TourExhibitions.Find(tourId, exhibitionId);
        if (relation is null) return RepositoryChangeResult.NotFound;
        var newTour = context.Tours.Find(request.TourId);
        var newExhibition = context.Exhibitions.Find(request.ExhibitionId);
        if (newTour is null || newExhibition is null) return RepositoryChangeResult.InvalidReference;
        if (tourId == request.TourId && exhibitionId == request.ExhibitionId)
            return RepositoryChangeResult.Success;
        if (context.TourExhibitions.Any(x => x.TourId == request.TourId && x.ExhibitionId == request.ExhibitionId))
            return RepositoryChangeResult.Conflict;

        // Составной первичный ключ нельзя менять у отслеживаемой EF Core записи.
        // Удаляем прежнюю связь и создаём новую в одной транзакции.
        using var transaction = context.Database.BeginTransaction();
        context.TourExhibitions.Remove(relation);
        context.SaveChanges();
        context.TourExhibitions.Add(new TourExhibition
        {
            TourId = newTour.Id,
            ExhibitionId = newExhibition.Id,
            Tour = newTour,
            Exhibition = newExhibition
        });
        context.SaveChanges();
        transaction.Commit();
        return RepositoryChangeResult.Success;
    }

    /// <summary>
    /// Удаляет связь экскурсии и выставки.
    /// </summary>
    /// <param name="tourId">Идентификатор экскурсии.</param>
    /// <param name="exhibitionId">Идентификатор выставки.</param>
    public bool Delete(int tourId, int exhibitionId)
    {
        var relation = context.TourExhibitions.Find(tourId, exhibitionId);
        if (relation is null) return false;
        context.TourExhibitions.Remove(relation);
        context.SaveChanges();
        return true;
    }

    /// <summary>
    /// Преобразует доменную сущность в ответ API.
    /// </summary>
    /// <param name="relation">Связь экскурсии и выставки.</param>
    private static TourExhibitionResponse ToResponse(TourExhibition relation) => new(
        relation.TourId, relation.ExhibitionId);
}
