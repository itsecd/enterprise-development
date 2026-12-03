using FoodDelivery.Domain.Entities;
using FoodDelivery.Domain.Interfaces;
using FoodDelivery.Infrastructure.EntityFrameworkCore.Context;
using Microsoft.EntityFrameworkCore;

namespace FoodDelivery.Infrastructure.EntityFrameworkCore.Repositories;

/// <summary>
/// Хранилище заказов в базе данных
/// </summary>
/// <param name="context">Контекст базы данных</param>
public sealed class EfOrderRepository(FoodDeliveryDbContext context)
    : EfRepositoryBase<Order>(context, x => x.Id), IOrderRepository
{
    /// <summary>
    /// Формирует запрос заказов вместе со связанными сущностями
    /// </summary>
    protected override IQueryable<Order> GetQuery() =>
        Items
            .Include(x => x.Customer)
            .Include(x => x.Restaurant)
            .Include(x => x.Courier);
}