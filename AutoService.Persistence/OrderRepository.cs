using AutoService.Domain;
using Microsoft.EntityFrameworkCore;

namespace AutoService.Persistence;

internal sealed class OrderRepository(AutoServiceDbContext db) : EfRepository<Order>(db), IOrderRepository
{
    protected override IQueryable<Order> Query => Entities
        .Include(order => order.Car)
        .Include(order => order.Client)
        .Include(order => order.Mechanic)
        .Include(order => order.WorkTypes);
}
