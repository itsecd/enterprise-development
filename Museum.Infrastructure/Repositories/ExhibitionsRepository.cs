using Microsoft.EntityFrameworkCore;
using Museum.Infrastructure.Data;
using Museum.Application.Repositories;
using Museum.Contracts;
using Museum.Domain.Entities;

namespace Museum.Infrastructure.Repositories;

/// <summary>
/// Работает с выставками в хранилище музея.
/// </summary>
/// <param name="context">Контекст базы данных.</param>
public class ExhibitionsRepository(MuseumDbContext context) : IExhibitionsRepository
{
    /// <summary>
    /// Возвращает все выставки.
    /// </summary>
    public async Task<IReadOnlyList<ExhibitionResponse>> GetAllAsync()
    {
        return (await context.Exhibitions.AsNoTracking().OrderBy(x => x.Id)
            .ToArrayAsync()).Select(ToResponse).ToArray();
    }

    /// <summary>
    /// Возвращает выставку по идентификатору.
    /// </summary>
    /// <param name="id">Идентификатор записи.</param>
    public async Task<ExhibitionResponse?> GetByIdAsync(int id)
    {
        var exhibition = await context.Exhibitions.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
        return exhibition is null ? null : ToResponse(exhibition);
    }

    /// <summary>
    /// Создаёт выставку.
    /// </summary>
    /// <param name="request">Данные запроса.</param>
    public async Task<ExhibitionResponse> CreateAsync(ExhibitionRequest request)
    {
        var exhibition = new Exhibition
        {
            Name = request.Name,
            Theme = request.Theme,
            HallNumber = request.HallNumber,
            StartDate = request.StartDate,
            EndDate = request.EndDate
        };
        context.Exhibitions.Add(exhibition);
        await context.SaveChangesAsync();
        return ToResponse(exhibition);
    }

    /// <summary>
    /// Изменяет выставку, если она существует.
    /// </summary>
    /// <param name="id">Идентификатор записи.</param>
    /// <param name="request">Данные запроса.</param>
    public async Task<bool> UpdateAsync(int id, ExhibitionRequest request)
    {
        var exhibition = await context.Exhibitions.FirstOrDefaultAsync(x => x.Id == id);
        if (exhibition is null) return false;
        exhibition.Name = request.Name;
        exhibition.Theme = request.Theme;
        exhibition.HallNumber = request.HallNumber;
        exhibition.StartDate = request.StartDate;
        exhibition.EndDate = request.EndDate;
        await context.SaveChangesAsync();
        return true;
    }

    /// <summary>
    /// Удаляет выставку вместе с её связями с экскурсиями.
    /// </summary>
    /// <param name="id">Идентификатор записи.</param>
    public async Task<bool> DeleteAsync(int id)
    {
        var exhibition = await context.Exhibitions.FirstOrDefaultAsync(x => x.Id == id);
        if (exhibition is null) return false;
        context.Exhibitions.Remove(exhibition);
        await context.SaveChangesAsync();
        return true;
    }

    /// <summary>
    /// Преобразует доменную сущность в ответ API.
    /// </summary>
    /// <param name="exhibition">Выставка.</param>
    private static ExhibitionResponse ToResponse(Exhibition exhibition) => new(
        exhibition.Id, exhibition.Name, exhibition.Theme,
        exhibition.HallNumber, exhibition.StartDate, exhibition.EndDate);
}
