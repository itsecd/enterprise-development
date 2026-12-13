using Microsoft.EntityFrameworkCore;
using Museum.Infrastructure.Data;
using Museum.Application.Repositories;
using Museum.Contracts;
using Museum.Domain.Entities;

namespace Museum.Infrastructure.Repositories;

/// <summary>
/// Работает с билетами в хранилище музея.
/// </summary>
/// <param name="context">Контекст базы данных.</param>
public class TicketsRepository(MuseumDbContext context) : ITicketsRepository
{
    /// <summary>
    /// Возвращает все билеты.
    /// </summary>
    public async Task<IReadOnlyList<TicketResponse>> GetAllAsync()
    {
        return (await context.Tickets.AsNoTracking().OrderBy(x => x.Id)
            .ToArrayAsync()).Select(ToResponse).ToArray();
    }

    /// <summary>
    /// Возвращает билет по идентификатору.
    /// </summary>
    /// <param name="id">Идентификатор записи.</param>
    public async Task<TicketResponse?> GetByIdAsync(int id)
    {
        var ticket = await context.Tickets.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
        return ticket is null ? null : ToResponse(ticket);
    }

    /// <summary>
    /// Создаёт билет при наличии экскурсии и посетителя.
    /// </summary>
    /// <param name="request">Данные запроса.</param>
    public async Task<TicketResponse?> CreateAsync(TicketRequest request)
    {
        var tour = await context.Tours.FindAsync(request.TourId);
        var visitor = await context.Visitors.FindAsync(request.VisitorId);
        if (tour is null || visitor is null) return null;
        var ticket = new Ticket
        {
            TourId = tour.Id,
            VisitorId = visitor.Id,
            Type = request.Type,
            Price = request.Price,
            Tour = tour,
            Visitor = visitor
        };
        context.Tickets.Add(ticket);
        await context.SaveChangesAsync();
        return ToResponse(ticket);
    }

    /// <summary>
    /// Изменяет билет и при необходимости обновляет связи.
    /// </summary>
    /// <param name="id">Идентификатор записи.</param>
    /// <param name="request">Данные запроса.</param>
    public async Task<RepositoryChangeResult> UpdateAsync(int id, TicketRequest request)
    {
        var ticket = await context.Tickets.FirstOrDefaultAsync(x => x.Id == id);
        if (ticket is null) return RepositoryChangeResult.NotFound;
        var tour = await context.Tours.FindAsync(request.TourId);
        var visitor = await context.Visitors.FindAsync(request.VisitorId);
        if (tour is null || visitor is null) return RepositoryChangeResult.InvalidReference;
        ticket.TourId = tour.Id;
        ticket.VisitorId = visitor.Id;
        ticket.Type = request.Type;
        ticket.Price = request.Price;
        ticket.Tour = tour;
        ticket.Visitor = visitor;
        await context.SaveChangesAsync();
        return RepositoryChangeResult.Success;
    }

    /// <summary>
    /// Удаляет билет и очищает его связи.
    /// </summary>
    /// <param name="id">Идентификатор записи.</param>
    public async Task<bool> DeleteAsync(int id)
    {
        var ticket = await context.Tickets.FirstOrDefaultAsync(x => x.Id == id);
        if (ticket is null) return false;
        context.Tickets.Remove(ticket);
        await context.SaveChangesAsync();
        return true;
    }

    /// <summary>
    /// Преобразует доменную сущность в ответ API.
    /// </summary>
    /// <param name="ticket">Билет.</param>
    private static TicketResponse ToResponse(Ticket ticket) => new(
        ticket.Id, ticket.TourId, ticket.VisitorId, ticket.Type, ticket.Price);
}
