using FoodDelivery.Domain.Entities;
using FoodDelivery.Domain.Interfaces;
using FoodDelivery.Infrastructure.EntityFrameworkCore.Context;
using Microsoft.EntityFrameworkCore;

namespace FoodDelivery.Infrastructure.EntityFrameworkCore.Repositories;

/// <summary>
/// Хранилище категорий блюд в базе данных
/// </summary>
/// <param name="context">Контекст базы данных</param>
public sealed class EfDishCategoryRepository(FoodDeliveryDbContext context)
    : EfRepositoryBase<DishCategory>(context, x => x.Id), IDishCategoryRepository
{
    /// <summary>
    /// Формирует запрос категорий вместе с их блюдами
    /// </summary>
    protected override IQueryable<DishCategory> GetQuery() =>
        Items.Include(x => x.Dishes);
}