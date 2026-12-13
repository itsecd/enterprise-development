using Museum.Application.Repositories;
using Museum.Contracts;
using Museum.Domain.Data;
using Museum.Domain.Entities;

namespace Museum.Infrastructure.Repositories.InMemory;

/// <summary>
/// Работает с билетами в хранилище музея в памяти.
/// </summary>
/// <param name="context">Контекст музея.</param>
public class InMemoryTicketsRepository(MuseumContext context) : ITicketsRepository
{
    /// <inheritdoc />
    public Task<IReadOnlyList<TicketResponse>> GetAllAsync()
    {
        lock (context)
        {
            return Task.FromResult<IReadOnlyList<TicketResponse>>(
                context.Tickets.OrderBy(x => x.Id).Select(ToResponse).ToArray());
        }
    }

    /// <inheritdoc />
    public Task<TicketResponse?> GetByIdAsync(int id)
    {
        lock (context)
        {
            var ticket = context.Tickets.FirstOrDefault(x => x.Id == id);
            return Task.FromResult<TicketResponse?>(ticket is null ? null : ToResponse(ticket));
        }
    }

    /// <inheritdoc />
    public Task<TicketResponse?> CreateAsync(TicketRequest request)
    {
        lock (context)
        {
            var tour = context.Tours.FirstOrDefault(x => x.Id == request.TourId);
            var visitor = context.Visitors.FirstOrDefault(x => x.Id == request.VisitorId);
            if (tour is null || visitor is null) return Task.FromResult<TicketResponse?>(null);
            var nextId = context.Tickets.Count == 0 ? 1 : context.Tickets.Max(x => x.Id) + 1;
            var ticket = new Ticket
            {
                Id = nextId,
                TourId = tour.Id,
                VisitorId = visitor.Id,
                Type = request.Type,
                Price = request.Price,
                Tour = tour,
                Visitor = visitor
            };
            context.Tickets.Add(ticket);
            tour.Tickets.Add(ticket);
            visitor.Tickets.Add(ticket);
            return Task.FromResult<TicketResponse?>(ToResponse(ticket));
        }
    }

    /// <inheritdoc />
    public Task<RepositoryChangeResult> UpdateAsync(int id, TicketRequest request)
    {
        lock (context)
        {
            var ticket = context.Tickets.FirstOrDefault(x => x.Id == id);
            if (ticket is null) return Task.FromResult(RepositoryChangeResult.NotFound);
            var tour = context.Tours.FirstOrDefault(x => x.Id == request.TourId);
            var visitor = context.Visitors.FirstOrDefault(x => x.Id == request.VisitorId);
            if (tour is null || visitor is null) return Task.FromResult(RepositoryChangeResult.InvalidReference);
            ticket.Tour.Tickets.Remove(ticket);
            ticket.Visitor.Tickets.Remove(ticket);
            ticket.TourId = tour.Id;
            ticket.VisitorId = visitor.Id;
            ticket.Type = request.Type;
            ticket.Price = request.Price;
            ticket.Tour = tour;
            ticket.Visitor = visitor;
            tour.Tickets.Add(ticket);
            visitor.Tickets.Add(ticket);
            return Task.FromResult(RepositoryChangeResult.Success);
        }
    }

    /// <inheritdoc />
    public Task<bool> DeleteAsync(int id)
    {
        lock (context)
        {
            var ticket = context.Tickets.FirstOrDefault(x => x.Id == id);
            if (ticket is null) return Task.FromResult(false);
            ticket.Tour.Tickets.Remove(ticket);
            ticket.Visitor.Tickets.Remove(ticket);
            context.Tickets.Remove(ticket);
            return Task.FromResult(true);
        }
    }

    /// <summary>
    /// Преобразует доменную сущность в ответ API.
    /// </summary>
    /// <param name="ticket">Доменная сущность.</param>
    private static TicketResponse ToResponse(Ticket ticket) => new(
        ticket.Id, ticket.TourId, ticket.VisitorId, ticket.Type, ticket.Price);
}
