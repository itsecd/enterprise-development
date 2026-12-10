using DryCleaning.Domain.Models;
using DryCleaning.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace DryCleaning.Infrastructure.Repositories;

/// <summary>
/// Реализация репозитория заказов (EFCore)
/// </summary>
/// <param name="context">Контекст базы данных химчистки</param>
public class EfCoreOrderRepository(DryCleaningDbContext context) : IOrderRepository
{
    /// <inheritdoc />
    public async Task<IEnumerable<Order>> GetAllAsync(CancellationToken ct = default)
        => await context.Orders
            .Include(o => o.Client)
            .Include(o => o.Item)
            .ThenInclude(i => i.Category)
            .ToListAsync(ct);

    /// <inheritdoc />
    public async Task<Order?> GetByIdAsync(int id, CancellationToken ct = default)
        => await context.Orders
            .Include(o => o.Client)
            .Include(o => o.Item)
            .ThenInclude(i => i.Category)
            .FirstOrDefaultAsync(o => o.Id == id, ct);

    /// <inheritdoc />
    public async Task AddAsync(Order entity, CancellationToken ct = default)
    {
        await context.Orders.AddAsync(entity, ct);
        await context.SaveChangesAsync(ct);
    }

    /// <inheritdoc />
    public async Task UpdateAsync(Order entity, CancellationToken ct = default)
    {
        context.Orders.Update(entity);
        await context.SaveChangesAsync(ct);
    }

    /// <inheritdoc />
    public async Task DeleteAsync(int id, CancellationToken ct = default)
    {
        var entity = await GetByIdAsync(id, ct);
        if (entity != null)
        {
            context.Orders.Remove(entity);
            await context.SaveChangesAsync(ct);
        }
    }
}
