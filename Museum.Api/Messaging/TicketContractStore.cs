using Museum.Contracts.Messages;
using Museum.Domain;
using Museum.Infrastructure.MySql;

namespace Museum.Api.Messaging;

/// <summary>
/// Сохраняет билеты из Kafka в базе данных музея
/// </summary>
internal sealed class TicketContractStore(MuseumDbContext db)
{
    /// <summary>
    /// Сохраняет посетителя и билет на существующую экскурсию
    /// </summary>
    public async Task<bool> SaveAsync(
        TicketContract contract,
        CancellationToken cancellationToken)
    {
        var tour = await db.Tours.FindAsync(
            new object[] { contract.TourId }, cancellationToken);

        if (tour is null)
        {
            return false;
        }

        db.Tickets.Add(new Ticket
        {
            Tour = tour,
            Visitor = new Visitor
            {
                FullName = contract.VisitorFullName,
                Phone = contract.VisitorPhone,
                BirthDate = contract.VisitorBirthDate
            },
            Type = contract.Type,
            Price = contract.Price
        });

        await db.SaveChangesAsync(cancellationToken);
        return true;
    }
}
