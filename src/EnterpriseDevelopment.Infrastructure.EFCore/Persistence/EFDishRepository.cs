using EnterpriseDevelopment.Infrastructure.EFCore.Persistence;
using EnterpriseDevelopment.Application.Repositories;
using EnterpriseDevelopment.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace EnterpriseDevelopment.Infrastructure.EFCore.Persistence;

/// <summary>
/// Репозиторий блюд на основе Entity Framework Core
/// </summary>
public class EfDishRepository(ApplicationDbContext context)
    : EfRepository<Dish>(context), IDishRepository
{
    /// <summary>
    /// Асинхронно получает все блюда со связанными данными
    /// </summary>
    public override async Task<List<Dish>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await Context.Dishes
            .Include(dish => dish.Category)
            .Include(dish => dish.Restaurant)
            .ToListAsync(cancellationToken);
    }

    /// <summary>
    /// Асинхронно получает блюдо по идентификатору со связанными данными
    /// </summary>
    public override async Task<Dish?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        return await Context.Dishes
            .Include(dish => dish.Category)
            .Include(dish => dish.Restaurant)
            .FirstOrDefaultAsync(dish => dish.Id == id, cancellationToken);
    }
}
