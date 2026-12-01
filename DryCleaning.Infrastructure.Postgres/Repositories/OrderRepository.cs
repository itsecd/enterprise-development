using DryCleaning.Domain;
using DryCleaning.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace DryCleaning.Infrastructure.Postgres.Repositories;

/// <summary>Реализация хранилища заказов.</summary>
public sealed class OrderRepository(DryCleaningDbContext db) : IOrderRepository
{
    private IQueryable<Order> Query => db.Orders.AsNoTracking().Include(x => x.Client)
        .Include(x => x.Item).ThenInclude(x => x.Category);

    /// <inheritdoc/>
    public async Task<IReadOnlyList<Order>> GetAllAsync() =>
        await Query.OrderBy(x => x.Id).ToListAsync();

    /// <inheritdoc/>
    public Task<Order?> GetByIdAsync(int id) =>
        Query.SingleOrDefaultAsync(x => x.Id == id);

    /// <inheritdoc/>
    public async Task<IReadOnlyList<Order>> GetByClientIdAsync(int clientId) =>
        await Query.Where(x => x.ClientId == clientId).OrderBy(x => x.Id).ToListAsync();

    /// <inheritdoc/>
    public async Task<Order> AddAsync(Order order)
    {
        order.ClientId = order.Client.ClientId;
        order.ItemId = order.Item.ItemId;
        db.Entry(order).State = EntityState.Added;
        await db.SaveChangesAsync();
        return order;
    }

    /// <inheritdoc/>
    public async Task<bool> UpdateAsync(Order order) =>
        await db.Orders.Where(x => x.Id == order.Id)
            .ExecuteUpdateAsync(setters => setters
                .SetProperty(x => x.ClientId, order.Client.ClientId)
                .SetProperty(x => x.ItemId, order.Item.ItemId)
                .SetProperty(x => x.Status, order.Status)
                .SetProperty(x => x.AcceptDate, order.AcceptDate)
                .SetProperty(x => x.CompletedDate, order.CompletedDate)
                .SetProperty(x => x.ProcessingDays, order.ProcessingDays)) > 0;

    /// <inheritdoc/>
    public async Task<bool> DeleteAsync(int id) =>
        await db.Orders.Where(x => x.Id == id).ExecuteDeleteAsync() > 0;

    /// <inheritdoc/>
    public Task<bool> HasOrdersForClientAsync(int clientId) =>
        db.Orders.AnyAsync(x => x.ClientId == clientId);

    /// <inheritdoc/>
    public Task<bool> HasOrdersForItemAsync(int itemId) =>
        db.Orders.AnyAsync(x => x.ItemId == itemId);
}
