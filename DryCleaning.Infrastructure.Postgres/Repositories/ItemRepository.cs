using DryCleaning.Domain;
using DryCleaning.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace DryCleaning.Infrastructure.Postgres.Repositories;

/// <summary>Реализация хранилища изделий.</summary>
public sealed class ItemRepository(DryCleaningDbContext db) : IItemRepository
{
    private IQueryable<Item> Query => db.Items.AsNoTracking().Include(x => x.Category);

    /// <inheritdoc/>
    public async Task<IReadOnlyList<Item>> GetAllAsync() =>
        await Query.OrderBy(x => x.ItemId).ToListAsync();

    /// <inheritdoc/>
    public Task<Item?> GetByIdAsync(int id) =>
        Query.SingleOrDefaultAsync(x => x.ItemId == id);

    /// <inheritdoc/>
    public async Task<IReadOnlyList<Item>> GetByCategoryIdAsync(int categoryId) =>
        await Query.Where(x => x.CategoryId == categoryId).OrderBy(x => x.ItemId).ToListAsync();

    /// <inheritdoc/>
    public async Task<Item> AddAsync(Item item)
    {
        item.CategoryId = item.Category.CategoryId;
        db.Entry(item).State = EntityState.Added;
        await db.SaveChangesAsync();
        return item;
    }

    /// <inheritdoc/>
    public async Task<bool> UpdateAsync(Item item) =>
        await db.Items.Where(x => x.ItemId == item.ItemId)
            .ExecuteUpdateAsync(setters => setters
                .SetProperty(x => x.Name, item.Name)
                .SetProperty(x => x.Material, item.Material)
                .SetProperty(x => x.CategoryId, item.Category.CategoryId)) > 0;

    /// <inheritdoc/>
    public async Task<bool> DeleteAsync(int id) =>
        await db.Items.Where(x => x.ItemId == id).ExecuteDeleteAsync() > 0;

    /// <inheritdoc/>
    public Task<bool> HasItemsForCategoryAsync(int categoryId) =>
        db.Items.AnyAsync(x => x.CategoryId == categoryId);
}
