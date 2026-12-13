using Microsoft.EntityFrameworkCore;
using Museum.Infrastructure.Data;
using Museum.Application.Repositories;
using Museum.Contracts;
using Museum.Domain.Entities;

namespace Museum.Infrastructure.Repositories;

/// <summary>
/// Работает со связями экскурсий и выставок в хранилище музея.
/// </summary>
/// <param name="context">Контекст базы данных.</param>
public class TourExhibitionsRepository(MuseumDbContext context) : ITourExhibitionsRepository
{
    /// <summary>
    /// Возвращает все связи экскурсий и выставок.
    /// </summary>
    public async Task<IReadOnlyList<TourExhibitionResponse>> GetAllAsync()
    {
        return (await context.TourExhibitions.AsNoTracking().OrderBy(x => x.TourId)
            .ThenBy(x => x.ExhibitionId).ToArrayAsync()).Select(ToResponse).ToArray();
    }

    /// <summary>
    /// Возвращает связь по составному ключу.
    /// </summary>
    /// <param name="tourId">Идентификатор экскурсии.</param>
    /// <param name="exhibitionId">Идентификатор выставки.</param>
    public async Task<TourExhibitionResponse?> GetByIdAsync(int tourId, int exhibitionId)
    {
        var relation = await context.TourExhibitions.AsNoTracking().FirstOrDefaultAsync(x =>
            x.TourId == tourId && x.ExhibitionId == exhibitionId);
        return relation is null ? null : ToResponse(relation);
    }

    /// <summary>
    /// Создаёт связь между экскурсией и выставкой.
    /// </summary>
    /// <param name="request">Данные запроса.</param>
    public async Task<(RepositoryChangeResult Status, TourExhibitionResponse? Response)> CreateAsync(TourExhibitionRequest request)
    {
        var tour = await context.Tours.FindAsync(request.TourId);
        var exhibition = await context.Exhibitions.FindAsync(request.ExhibitionId);
        if (tour is null || exhibition is null) return (RepositoryChangeResult.InvalidReference, null);
        if (await context.TourExhibitions.AnyAsync(x => x.TourId == request.TourId && x.ExhibitionId == request.ExhibitionId))
            return (RepositoryChangeResult.Conflict, null);
        var relation = new TourExhibition
        {
            TourId = tour.Id,
            ExhibitionId = exhibition.Id,
            Tour = tour,
            Exhibition = exhibition
        };
        context.TourExhibitions.Add(relation);
        await context.SaveChangesAsync();
        return (RepositoryChangeResult.Success, ToResponse(relation));
    }

    /// <summary>
    /// Изменяет связь с проверкой дублирования.
    /// </summary>
    /// <param name="tourId">Идентификатор экскурсии.</param>
    /// <param name="exhibitionId">Идентификатор выставки.</param>
    /// <param name="request">Данные запроса.</param>
    public async Task<RepositoryChangeResult> UpdateAsync(int tourId, int exhibitionId, TourExhibitionRequest request)
    {
        var relation = await context.TourExhibitions.FindAsync(tourId, exhibitionId);
        if (relation is null) return RepositoryChangeResult.NotFound;
        var newTour = await context.Tours.FindAsync(request.TourId);
        var newExhibition = await context.Exhibitions.FindAsync(request.ExhibitionId);
        if (newTour is null || newExhibition is null) return RepositoryChangeResult.InvalidReference;
        if (tourId == request.TourId && exhibitionId == request.ExhibitionId)
            return RepositoryChangeResult.Success;
        if (await context.TourExhibitions.AnyAsync(x => x.TourId == request.TourId && x.ExhibitionId == request.ExhibitionId))
            return RepositoryChangeResult.Conflict;

        // Составной первичный ключ нельзя менять у отслеживаемой EF Core записи.
        // Удаляем прежнюю связь и создаём новую в одной транзакции.
        await using var transaction = await context.Database.BeginTransactionAsync();
        context.TourExhibitions.Remove(relation);
        await context.SaveChangesAsync();
        context.TourExhibitions.Add(new TourExhibition
        {
            TourId = newTour.Id,
            ExhibitionId = newExhibition.Id,
            Tour = newTour,
            Exhibition = newExhibition
        });
        await context.SaveChangesAsync();
        await transaction.CommitAsync();
        return RepositoryChangeResult.Success;
    }

    /// <summary>
    /// Удаляет связь экскурсии и выставки.
    /// </summary>
    /// <param name="tourId">Идентификатор экскурсии.</param>
    /// <param name="exhibitionId">Идентификатор выставки.</param>
    public async Task<bool> DeleteAsync(int tourId, int exhibitionId)
    {
        var relation = await context.TourExhibitions.FindAsync(tourId, exhibitionId);
        if (relation is null) return false;
        context.TourExhibitions.Remove(relation);
        await context.SaveChangesAsync();
        return true;
    }

    /// <summary>
    /// Преобразует доменную сущность в ответ API.
    /// </summary>
    /// <param name="relation">Связь экскурсии и выставки.</param>
    private static TourExhibitionResponse ToResponse(TourExhibition relation) => new(
        relation.TourId, relation.ExhibitionId);
}
