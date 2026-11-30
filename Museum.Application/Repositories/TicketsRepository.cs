using Microsoft.EntityFrameworkCore;
using Museum.Application.Data;
using Museum.Contracts;
using Museum.Domain.Entities;

namespace Museum.Application.Repositories;

/// <summary>
/// Работает с билетами в хранилище музея.
/// </summary>
/// <param name="context">Контекст базы данных.</param>
public class TicketsRepository(MuseumDbContext context) : ITicketsRepository
{
    /// <summary>
    /// Возвращает все билеты.
    /// </summary>
    public IReadOnlyList<TicketResponse> GetAll()
    {
        return context.Tickets.AsNoTracking().OrderBy(x => x.Id)
            .ToArray().Select(ToResponse).ToArray();
    }

    /// <summary>
    /// Возвращает билет по идентификатору.
    /// </summary>
    /// <param name="id">Идентификатор записи.</param>
    public TicketResponse? GetById(int id)
    {
        var ticket = context.Tickets.AsNoTracking().FirstOrDefault(x => x.Id == id);
        return ticket is null ? null : ToResponse(ticket);
    }

    /// <summary>
    /// Создаёт билет при наличии экскурсии и посетителя.
    /// </summary>
    /// <param name="request">Данные запроса.</param>
    public TicketResponse? Create(TicketRequest request)
    {
        var tour = context.Tours.Find(request.TourId);
        var visitor = context.Visitors.Find(request.VisitorId);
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
        context.SaveChanges();
        return ToResponse(ticket);
    }

    /// <summary>
    /// Изменяет билет и при необходимости обновляет связи.
    /// </summary>
    /// <param name="id">Идентификатор записи.</param>
    /// <param name="request">Данные запроса.</param>
    public RepositoryChangeResult Update(int id, TicketRequest request)
    {
        var ticket = context.Tickets.FirstOrDefault(x => x.Id == id);
        if (ticket is null) return RepositoryChangeResult.NotFound;
        var tour = context.Tours.Find(request.TourId);
        var visitor = context.Visitors.Find(request.VisitorId);
        if (tour is null || visitor is null) return RepositoryChangeResult.InvalidReference;
        ticket.TourId = tour.Id;
        ticket.VisitorId = visitor.Id;
        ticket.Type = request.Type;
        ticket.Price = request.Price;
        ticket.Tour = tour;
        ticket.Visitor = visitor;
        context.SaveChanges();
        return RepositoryChangeResult.Success;
    }

    /// <summary>
    /// Удаляет билет и очищает его связи.
    /// </summary>
    /// <param name="id">Идентификатор записи.</param>
    public bool Delete(int id)
    {
        var ticket = context.Tickets.FirstOrDefault(x => x.Id == id);
        if (ticket is null) return false;
        context.Tickets.Remove(ticket);
        context.SaveChanges();
        return true;
    }

    /// <summary>
    /// Преобразует доменную сущность в ответ API.
    /// </summary>
    /// <param name="ticket">Билет.</param>
    private static TicketResponse ToResponse(Ticket ticket) => new(
        ticket.Id, ticket.TourId, ticket.VisitorId, ticket.Type, ticket.Price);
}
