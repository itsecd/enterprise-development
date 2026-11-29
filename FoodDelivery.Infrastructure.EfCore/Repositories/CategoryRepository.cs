using FoodDelivery.Application.Repositories;
using FoodDelivery.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace FoodDelivery.Infrastructure.EfCore.Repositories;

/// <summary>
/// EF Core реализация репозитория категорий блюд.
/// </summary>
/// <param name="dbContext">Контекст базы данных.</param>
public sealed class CategoryRepository(FoodDeliveryDbContext dbContext) : ICategoryRepository
{
    /// <inheritdoc/>
    public async Task<IReadOnlyList<Category>> GetAllAsync(CancellationToken ct = default)
        => await dbContext.Categories.AsNoTracking().ToListAsync(ct);

    /// <inheritdoc/>
    public Task<Category?> GetByIdAsync(int id, CancellationToken ct = default)
        => dbContext.Categories.FirstOrDefaultAsync(c => c.Id == id, ct);

    /// <inheritdoc/>
    public Task<bool> ExistsAsync(int id, CancellationToken ct = default)
        => dbContext.Categories.AnyAsync(c => c.Id == id, ct);

    /// <inheritdoc/>
    public Task<bool> HasDishesAsync(int id, CancellationToken ct = default)
        => dbContext.Dishes.AnyAsync(d => EF.Property<int>(d, "CategoryId") == id, ct);

    /// <inheritdoc/>
    public async Task AddAsync(Category category, CancellationToken ct = default)
    {
        dbContext.Categories.Add(category);
        await dbContext.SaveChangesAsync(ct);
    }

    /// <inheritdoc/>
    public Task SaveChangesAsync(CancellationToken ct = default)
        => dbContext.SaveChangesAsync(ct);

    /// <inheritdoc/>
    public async Task RemoveAsync(Category category, CancellationToken ct = default)
    {
        dbContext.Categories.Remove(category);
        await dbContext.SaveChangesAsync(ct);
    }
}
