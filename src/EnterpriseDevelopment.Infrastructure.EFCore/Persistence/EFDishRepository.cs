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
    /// Получает все блюда со связанными данными
    /// </summary>
    public override IEnumerable<Dish> GetAll()
    {
        return Context.Dishes
            .Include(dish => dish.Category)
            .Include(dish => dish.Restaurant)
            .ToList();
    }

    /// <summary>
    /// Получает блюдо по идентификатору со связанными данными
    /// </summary>
    public override Dish? GetById(int id)
    {
        return Context.Dishes
            .Include(dish => dish.Category)
            .Include(dish => dish.Restaurant)
            .FirstOrDefault(dish => dish.Id == id);
    }

    /// <summary>
    /// Асинхронно получает все блюда со связанными данными
    /// </summary>
    public override async Task<List<Dish>> GetAllAsync()
    {
        return await Context.Dishes
            .Include(dish => dish.Category)
            .Include(dish => dish.Restaurant)
            .ToListAsync();
    }

    /// <summary>
    /// Асинхронно получает блюдо по идентификатору со связанными данными
    /// </summary>
    public override async Task<Dish?> GetByIdAsync(int id)
    {
        return await Context.Dishes
            .Include(dish => dish.Category)
            .Include(dish => dish.Restaurant)
            .FirstOrDefaultAsync(dish => dish.Id == id);
    }
}
