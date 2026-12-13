using Museum.Application.Repositories;
using Museum.Contracts;
using Museum.Domain.Data;
using Museum.Domain.Entities;

namespace Museum.Infrastructure.Repositories.InMemory;

/// <summary>
/// Работает с посетителями в хранилище музея в памяти.
/// </summary>
/// <param name="context">Контекст музея.</param>
public class InMemoryVisitorsRepository(MuseumContext context) : IVisitorsRepository
{
    /// <inheritdoc />
    public Task<IReadOnlyList<VisitorResponse>> GetAllAsync()
    {
        lock (context)
        {
            return Task.FromResult<IReadOnlyList<VisitorResponse>>(
                context.Visitors.OrderBy(x => x.Id).Select(ToResponse).ToArray());
        }
    }

    /// <inheritdoc />
    public Task<VisitorResponse?> GetByIdAsync(int id)
    {
        lock (context)
        {
            var visitor = context.Visitors.FirstOrDefault(x => x.Id == id);
            return Task.FromResult<VisitorResponse?>(visitor is null ? null : ToResponse(visitor));
        }
    }

    /// <inheritdoc />
    public Task<VisitorResponse> CreateAsync(VisitorRequest request)
    {
        lock (context)
        {
            var nextId = context.Visitors.Count == 0 ? 1 : context.Visitors.Max(x => x.Id) + 1;
            var visitor = new Visitor
            {
                Id = nextId,
                FullName = request.FullName,
                Phone = request.Phone,
                BirthDate = request.BirthDate
            };
            context.Visitors.Add(visitor);
            return Task.FromResult(ToResponse(visitor));
        }
    }

    /// <inheritdoc />
    public Task<bool> UpdateAsync(int id, VisitorRequest request)
    {
        lock (context)
        {
            var visitor = context.Visitors.FirstOrDefault(x => x.Id == id);
            if (visitor is null) return Task.FromResult(false);
            visitor.FullName = request.FullName;
            visitor.Phone = request.Phone;
            visitor.BirthDate = request.BirthDate;
            return Task.FromResult(true);
        }
    }

    /// <inheritdoc />
    public Task<bool> DeleteAsync(int id)
    {
        lock (context)
        {
            var visitor = context.Visitors.FirstOrDefault(x => x.Id == id);
            if (visitor is null) return Task.FromResult(false);
            foreach (var ticket in context.Tickets.Where(x => x.VisitorId == id).ToList())
            {
                ticket.Tour.Tickets.Remove(ticket);
                visitor.Tickets.Remove(ticket);
                context.Tickets.Remove(ticket);
            }
            context.Visitors.Remove(visitor);
            return Task.FromResult(true);
        }
    }

    /// <summary>
    /// Преобразует доменную сущность в ответ API.
    /// </summary>
    /// <param name="visitor">Доменная сущность.</param>
    private static VisitorResponse ToResponse(Visitor visitor) => new(
        visitor.Id, visitor.FullName, visitor.Phone, visitor.BirthDate);
}
