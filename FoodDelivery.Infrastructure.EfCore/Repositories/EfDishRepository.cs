using FoodDelivery.Domain;
using Microsoft.EntityFrameworkCore;

namespace FoodDelivery.Infrastructure.EfCore.Repositories;

/// <summary>
/// EF Core-репозиторий блюд меню.
/// </summary>
/// <param name="context">Контекст базы данных.</param>
public class EfDishRepository(FoodDeliveryDbContext context) : EfCoreRepositoryBase<Dish>(context)
{
    /// <inheritdoc />
    public override async Task<IReadOnlyList<Dish>> GetAllAsync()
    {
        return await DbSet
            .Include(dish => dish.Category)
            .OrderBy(dish => dish.Id)
            .ToListAsync();
    }

    /// <inheritdoc />
    public override async Task<Dish?> GetByIdAsync(int id)
    {
        return await DbSet
            .Include(dish => dish.Category)
            .FirstOrDefaultAsync(dish => dish.Id == id);
    }

    /// <inheritdoc />
    public override async Task<Dish> AddAsync(Dish entity)
    {
        var category = await Context.Categories.FindAsync(entity.CategoryId)
            ?? throw new KeyNotFoundException($"Категория с идентификатором {entity.CategoryId} не найдена.");

        entity.Category = category;
        await DbSet.AddAsync(entity);
        await Context.SaveChangesAsync();
        return entity;
    }

    /// <inheritdoc />
    public override async Task<Dish> UpdateAsync(int id, Dish entity)
    {
        var existing = await DbSet
            .Include(dish => dish.Category)
            .FirstOrDefaultAsync(dish => dish.Id == id)
            ?? throw new KeyNotFoundException($"Блюдо с идентификатором {id} не найдено.");

        var category = await Context.Categories.FindAsync(entity.CategoryId)
            ?? throw new KeyNotFoundException($"Категория с идентификатором {entity.CategoryId} не найдена.");

        Context.Entry(existing).CurrentValues.SetValues(entity);
        existing.Id = id;
        existing.Category = category;

        await Context.SaveChangesAsync();
        return existing;
    }
}
