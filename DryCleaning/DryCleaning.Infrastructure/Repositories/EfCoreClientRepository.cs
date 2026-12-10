using DryCleaning.Domain.Models;
using DryCleaning.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace DryCleaning.Infrastructure.Repositories;

/// <summary>
/// Реализация репозитория клиентов (EFCore)
/// </summary>
/// <param name="context">Контекст базы данных химчистки</param>
public class EfCoreClientRepository(DryCleaningDbContext context) : IClientRepository
{
    /// <inheritdoc />
    public async Task<IEnumerable<Client>> GetAllAsync(CancellationToken ct = default)
        => await context.Clients.ToListAsync(ct);

    /// <inheritdoc />
    public async Task<Client?> GetByIdAsync(int id, CancellationToken ct = default)
        => await context.Clients.FindAsync([id], ct);

    /// <inheritdoc />
    public async Task AddAsync(Client entity, CancellationToken ct = default)
    {
        await context.Clients.AddAsync(entity, ct);
        await context.SaveChangesAsync(ct);
    }

    /// <inheritdoc />
    public async Task UpdateAsync(Client entity, CancellationToken ct = default)
    {
        context.Clients.Update(entity);
        await context.SaveChangesAsync(ct);
    }

    /// <inheritdoc />
    public async Task DeleteAsync(int id, CancellationToken ct = default)
    {
        var entity = await GetByIdAsync(id, ct);
        if (entity != null)
        {
            context.Clients.Remove(entity);
            await context.SaveChangesAsync(ct);
        }
    }
}
