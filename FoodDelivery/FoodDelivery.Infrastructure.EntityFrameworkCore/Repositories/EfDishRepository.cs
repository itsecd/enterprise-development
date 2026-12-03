using FoodDelivery.Domain.Entities;
using FoodDelivery.Domain.Interfaces;
using FoodDelivery.Infrastructure.EntityFrameworkCore.Context;
using Microsoft.EntityFrameworkCore;

namespace FoodDelivery.Infrastructure.EntityFrameworkCore.Repositories;

/// <summary>
/// Хранилище блюд в базе данных
/// </summary>
/// <param name="context">Контекст базы данных</param>
public sealed class EfDishRepository(FoodDeliveryDbContext context)
    : EfRepositoryBase<Dish>(context, x => x.Id), IDishRepository
{
    /// <summary>
    /// Формирует запрос блюд вместе с их категориями и ресторанами
    /// </summary>
    protected override IQueryable<Dish> GetQuery() =>
        Items
            .Include(x => x.Category)
            .Include(x => x.Restaurant);
}