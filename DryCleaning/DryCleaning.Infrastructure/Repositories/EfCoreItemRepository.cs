using DryCleaning.Domain.Models;
using DryCleaning.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace DryCleaning.Infrastructure.Repositories;

/// <summary>
/// Реализация репозитория изделий (EFCore)
/// </summary>
/// <param name="context">Контекст базы данных химчистки</param>
public class EfCoreItemRepository(DryCleaningDbContext context) : IItemRepository
{
    /// <inheritdoc />
    public async Task<IEnumerable<Item>> GetAllAsync(CancellationToken ct = default)
        => await context.Items.Include(i => i.Category).ToListAsync(ct);

    /// <inheritdoc />
    public async Task<Item?> GetByIdAsync(int id, CancellationToken ct = default)
        => await context.Items.Include(i => i.Category).FirstOrDefaultAsync(i => i.Id == id, ct);

    /// <inheritdoc />
    public async Task AddAsync(Item entity, CancellationToken ct = default)
    {
        await context.Items.AddAsync(entity, ct);
        await context.SaveChangesAsync(ct);
    }

    /// <inheritdoc />
    public async Task UpdateAsync(Item entity, CancellationToken ct = default)
    {
        context.Items.Update(entity);
        await context.SaveChangesAsync(ct);
    }

    /// <inheritdoc />
    public async Task DeleteAsync(int id, CancellationToken ct = default)
    {
        var entity = await GetByIdAsync(id, ct);
        if (entity != null)
        {
            context.Items.Remove(entity);
            await context.SaveChangesAsync(ct);
        }
    }
}
