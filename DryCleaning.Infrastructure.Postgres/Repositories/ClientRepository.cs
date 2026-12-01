using DryCleaning.Domain;
using DryCleaning.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace DryCleaning.Infrastructure.Postgres.Repositories;

/// <summary>Реализация хранилища клиентов.</summary>
public sealed class ClientRepository(DryCleaningDbContext db) : IClientRepository
{
    private IQueryable<Client> Query => db.Clients.AsNoTracking();

    /// <inheritdoc/>
    public async Task<IReadOnlyList<Client>> GetAllAsync() =>
        await Query.OrderBy(x => x.ClientId).ToListAsync();

    /// <inheritdoc/>
    public Task<Client?> GetByIdAsync(int id) =>
        Query.SingleOrDefaultAsync(x => x.ClientId == id);

    /// <inheritdoc/>
    public async Task<Client> AddAsync(Client client)
    {
        db.Entry(client).State = EntityState.Added;
        await db.SaveChangesAsync();
        return client;
    }

    /// <inheritdoc/>
    public async Task<bool> UpdateAsync(Client client) =>
        await db.Clients.Where(x => x.ClientId == client.ClientId)
            .ExecuteUpdateAsync(setters => setters
                .SetProperty(x => x.FullName, client.FullName)
                .SetProperty(x => x.PhoneNumber, client.PhoneNumber)) > 0;

    /// <inheritdoc/>
    public async Task<bool> DeleteAsync(int id) =>
        await db.Clients.Where(x => x.ClientId == id).ExecuteDeleteAsync() > 0;
}
