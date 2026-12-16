using FoodDelivery.Domain.Models;
using FoodDelivery.Domain.Repositories;
using Microsoft.EntityFrameworkCore;

namespace FoodDelivery.Infrastructure.EfCore.Repositories;

/// <summary>Хранит блюда в MySQL</summary>
/// <param name="context">Контекст базы данных</param>
public sealed class DishRepository(FoodDeliveryDbContext context)
    : EfCoreRepository<Dish>(context), IDishRepository
{
    /// <inheritdoc/>
    protected override IQueryable<Dish> Query => Context.Dishes
        .Include(dish => dish.Category)
        .Include(dish => dish.Restaurant);

    /// <inheritdoc/>
    public override async Task<bool> UpdateAsync(Dish entity, CancellationToken cancellationToken = default)
    {
        var query = Context.Dishes.Where(dish => dish.Id == entity.Id);
        var count = await FoodDeliveryDbContext.ExecuteWriteAsync(() => query.ExecuteUpdateAsync(
            setters => setters
                .SetProperty(dish => dish.Name, entity.Name)
                .SetProperty(dish => dish.Weight, entity.Weight)
                .SetProperty(dish => dish.Price, entity.Price)
                .SetProperty(dish => dish.CategoryId, entity.CategoryId)
                .SetProperty(dish => dish.RestaurantId, entity.RestaurantId),
            cancellationToken));

        return count > 0;
    }

    /// <inheritdoc/>
    public Task<bool> IsUsedInOrdersAsync(int dishId, CancellationToken cancellationToken = default)
    {
        return Context.OrderItems.AnyAsync(item => item.DishId == dishId, cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<IReadOnlyList<Dish>> GetByCategoryAsync(
        int categoryId, CancellationToken cancellationToken = default)
    {
        return await Query.Where(dish => dish.CategoryId == categoryId)
            .OrderBy(dish => dish.Id)
            .ToListAsync(cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<IReadOnlyList<Dish>> GetByRestaurantAsync(
        int restaurantId, CancellationToken cancellationToken = default)
    {
        return await Query.Where(dish => dish.RestaurantId == restaurantId)
            .OrderBy(dish => dish.Id)
            .ToListAsync(cancellationToken);
    }
}
