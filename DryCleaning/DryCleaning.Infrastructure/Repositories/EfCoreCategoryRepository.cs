using DryCleaning.Domain.Models;
using DryCleaning.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace DryCleaning.Infrastructure.Repositories;

/// <summary>
/// Реализация репозитория категорий изделий (EFCore)
/// </summary>
/// <param name="context">Контекст базы данных химчистки</param>
public class EfCoreCategoryRepository(DryCleaningDbContext context) : ICategoryRepository
{
    /// <inheritdoc />
    public async Task<IEnumerable<Category>> GetAllAsync(CancellationToken ct = default)
        => await context.Categories.ToListAsync(ct);

    /// <inheritdoc />
    public async Task<Category?> GetByIdAsync(int id, CancellationToken ct = default)
        => await context.Categories.FindAsync([id], ct);

    /// <inheritdoc />
    public async Task AddAsync(Category entity, CancellationToken ct = default)
    {
        await context.Categories.AddAsync(entity, ct);
        await context.SaveChangesAsync(ct);
    }

    /// <inheritdoc />
    public async Task UpdateAsync(Category entity, CancellationToken ct = default)
    {
        context.Categories.Update(entity);
        await context.SaveChangesAsync(ct);
    }

    /// <inheritdoc />
    public async Task DeleteAsync(int id, CancellationToken ct = default)
    {
        var entity = await GetByIdAsync(id, ct);
        if (entity != null)
        {
            context.Categories.Remove(entity);
            await context.SaveChangesAsync(ct);
        }
    }
}
