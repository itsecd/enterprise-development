using System.Linq.Expressions;
using FoodDelivery.Application;
using FoodDelivery.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace FoodDelivery.Infrastructure;

/// <summary>
/// Работает с данными клиентов в PostgreSQL.
/// </summary>
/// <param name="context">Контекст базы данных.</param>
public class ClientRepository(FoodDeliveryDbContext context) : IRepository<Client>
{
    /// <inheritdoc />
    public async Task<IReadOnlyList<Client>> GetAllAsync(CancellationToken cancellationToken)
        => await context.Clients.AsNoTracking().OrderBy(entity => entity.Id).ToListAsync(cancellationToken);

    /// <inheritdoc />
    public Task<Client?> GetByIdAsync(int id, CancellationToken cancellationToken)
        => context.Clients.AsNoTracking().SingleOrDefaultAsync(entity => entity.Id == id, cancellationToken);

    /// <inheritdoc />
    public Task<bool> AnyAsync(Expression<Func<Client, bool>> predicate, CancellationToken cancellationToken)
        => context.Clients.AnyAsync(predicate, cancellationToken);

    /// <inheritdoc />
    public async Task<Client> AddAsync(Client entity, CancellationToken cancellationToken)
    {
        context.Clients.Add(entity);
        await context.SaveChangesAsync(cancellationToken);
        return entity;
    }

    /// <inheritdoc />
    public async Task<bool> UpdateAsync(int id, Client entity, CancellationToken cancellationToken)
    {
        var existing = await context.Clients.FindAsync([id], cancellationToken);
        if (existing is null)
        {
            return false;
        }

        entity.Id = id;
        var entry = context.Entry(existing);
        entry.CurrentValues.SetValues(entity);
        return await context.TrySaveChangesAsync(entry, cancellationToken);
    }

    /// <inheritdoc />
    public async Task<bool> DeleteAsync(int id, CancellationToken cancellationToken)
    {
        var entity = await context.Clients.FindAsync([id], cancellationToken);
        if (entity is null)
        {
            return false;
        }

        var entry = context.Clients.Remove(entity);
        return await context.TrySaveChangesAsync(entry, cancellationToken);
    }
}
