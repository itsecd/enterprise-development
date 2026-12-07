using Microsoft.EntityFrameworkCore;
using Museum.Infrastructure.Data;
using Museum.Application.Repositories;
using Museum.Contracts;
using Museum.Domain.Entities;

namespace Museum.Infrastructure.Repositories;

/// <summary>
/// Работает с посетителями в хранилище музея.
/// </summary>
/// <param name="context">Контекст базы данных.</param>
public class VisitorsRepository(MuseumDbContext context) : IVisitorsRepository
{
    /// <summary>
    /// Возвращает всех посетителей.
    /// </summary>
    public async Task<IReadOnlyList<VisitorResponse>> GetAllAsync()
    {
        return (await context.Visitors.AsNoTracking().OrderBy(x => x.Id)
            .ToArrayAsync()).Select(ToResponse).ToArray();
    }

    /// <summary>
    /// Возвращает посетителя по идентификатору.
    /// </summary>
    /// <param name="id">Идентификатор записи.</param>
    public async Task<VisitorResponse?> GetByIdAsync(int id)
    {
        var visitor = await context.Visitors.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
        return visitor is null ? null : ToResponse(visitor);
    }

    /// <summary>
    /// Создаёт посетителя.
    /// </summary>
    /// <param name="request">Данные запроса.</param>
    public async Task<VisitorResponse> CreateAsync(VisitorRequest request)
    {
        var visitor = new Visitor
        {
            FullName = request.FullName,
            Phone = request.Phone,
            BirthDate = request.BirthDate
        };
        context.Visitors.Add(visitor);
        await context.SaveChangesAsync();
        return ToResponse(visitor);
    }

    /// <summary>
    /// Изменяет существующего посетителя.
    /// </summary>
    /// <param name="id">Идентификатор записи.</param>
    /// <param name="request">Данные запроса.</param>
    public async Task<bool> UpdateAsync(int id, VisitorRequest request)
    {
        var visitor = await context.Visitors.FirstOrDefaultAsync(x => x.Id == id);
        if (visitor is null) return false;
        visitor.FullName = request.FullName;
        visitor.Phone = request.Phone;
        visitor.BirthDate = request.BirthDate;
        await context.SaveChangesAsync();
        return true;
    }

    /// <summary>
    /// Удаляет посетителя вместе с его билетами.
    /// </summary>
    /// <param name="id">Идентификатор записи.</param>
    public async Task<bool> DeleteAsync(int id)
    {
        var visitor = await context.Visitors.FirstOrDefaultAsync(x => x.Id == id);
        if (visitor is null) return false;
        context.Visitors.Remove(visitor);
        await context.SaveChangesAsync();
        return true;
    }

    /// <summary>
    /// Преобразует доменную сущность в ответ API.
    /// </summary>
    /// <param name="visitor">Посетитель.</param>
    private static VisitorResponse ToResponse(Visitor visitor) => new(
        visitor.Id, visitor.FullName, visitor.Phone, visitor.BirthDate);
}
