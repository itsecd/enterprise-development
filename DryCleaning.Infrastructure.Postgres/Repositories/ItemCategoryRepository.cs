using DryCleaning.Domain;
using DryCleaning.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace DryCleaning.Infrastructure.Postgres.Repositories;

/// <summary>Реализация хранилища категорий изделий.</summary>
public sealed class ItemCategoryRepository(DryCleaningDbContext db) : IItemCategoryRepository
{
    private IQueryable<ItemCategory> Query => db.Categories.AsNoTracking();

    /// <inheritdoc/>
    public async Task<IReadOnlyList<ItemCategory>> GetAllAsync() =>
        await Query.OrderBy(x => x.CategoryId).ToListAsync();

    /// <inheritdoc/>
    public Task<ItemCategory?> GetByIdAsync(int id) =>
        Query.SingleOrDefaultAsync(x => x.CategoryId == id);

    /// <inheritdoc/>
    public async Task<ItemCategory> AddAsync(ItemCategory category)
    {
        db.Entry(category).State = EntityState.Added;
        await db.SaveChangesAsync();
        return category;
    }

    /// <inheritdoc/>
    public async Task<bool> UpdateAsync(ItemCategory category) =>
        await db.Categories.Where(x => x.CategoryId == category.CategoryId)
            .ExecuteUpdateAsync(setters => setters
                .SetProperty(x => x.CategoryName, category.CategoryName)
                .SetProperty(x => x.RecommendedCleaningType, category.RecommendedCleaningType)
                .SetProperty(x => x.Price, category.Price)) > 0;

    /// <inheritdoc/>
    public async Task<bool> DeleteAsync(int id) =>
        await db.Categories.Where(x => x.CategoryId == id).ExecuteDeleteAsync() > 0;

    /// <inheritdoc/>
    public Task<bool> HasItemsForCategoryAsync(int categoryId) =>
        db.Items.AnyAsync(x => x.CategoryId == categoryId);
}
