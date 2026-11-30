using Microsoft.EntityFrameworkCore;
using Museum.Application.Data;
using Museum.Contracts;
using Museum.Domain.Entities;

namespace Museum.Application.Repositories;

/// <summary>
/// Работает с посетителями в хранилище музея.
/// </summary>
/// <param name="context">Контекст базы данных.</param>
public class VisitorsRepository(MuseumDbContext context) : IVisitorsRepository
{
    /// <summary>
    /// Возвращает всех посетителей.
    /// </summary>
    public IReadOnlyList<VisitorResponse> GetAll()
    {
        return context.Visitors.AsNoTracking().OrderBy(x => x.Id)
            .ToArray().Select(ToResponse).ToArray();
    }

    /// <summary>
    /// Возвращает посетителя по идентификатору.
    /// </summary>
    /// <param name="id">Идентификатор записи.</param>
    public VisitorResponse? GetById(int id)
    {
        var visitor = context.Visitors.AsNoTracking().FirstOrDefault(x => x.Id == id);
        return visitor is null ? null : ToResponse(visitor);
    }

    /// <summary>
    /// Создаёт посетителя.
    /// </summary>
    /// <param name="request">Данные запроса.</param>
    public VisitorResponse Create(VisitorRequest request)
    {
        var visitor = new Visitor
        {
            FullName = request.FullName,
            Phone = request.Phone,
            BirthDate = request.BirthDate
        };
        context.Visitors.Add(visitor);
        context.SaveChanges();
        return ToResponse(visitor);
    }

    /// <summary>
    /// Изменяет существующего посетителя.
    /// </summary>
    /// <param name="id">Идентификатор записи.</param>
    /// <param name="request">Данные запроса.</param>
    public bool Update(int id, VisitorRequest request)
    {
        var visitor = context.Visitors.FirstOrDefault(x => x.Id == id);
        if (visitor is null) return false;
        visitor.FullName = request.FullName;
        visitor.Phone = request.Phone;
        visitor.BirthDate = request.BirthDate;
        context.SaveChanges();
        return true;
    }

    /// <summary>
    /// Удаляет посетителя вместе с его билетами.
    /// </summary>
    /// <param name="id">Идентификатор записи.</param>
    public bool Delete(int id)
    {
        var visitor = context.Visitors.FirstOrDefault(x => x.Id == id);
        if (visitor is null) return false;
        context.Visitors.Remove(visitor);
        context.SaveChanges();
        return true;
    }

    /// <summary>
    /// Преобразует доменную сущность в ответ API.
    /// </summary>
    /// <param name="visitor">Посетитель.</param>
    private static VisitorResponse ToResponse(Visitor visitor) => new(
        visitor.Id, visitor.FullName, visitor.Phone, visitor.BirthDate);
}
