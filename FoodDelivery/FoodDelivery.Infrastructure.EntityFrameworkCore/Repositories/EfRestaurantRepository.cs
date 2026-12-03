using FoodDelivery.Domain.Entities;
using FoodDelivery.Domain.Interfaces;
using FoodDelivery.Infrastructure.EntityFrameworkCore.Context;

namespace FoodDelivery.Infrastructure.EntityFrameworkCore.Repositories;

/// <summary>
/// Хранилище ресторанов в базе данных
/// </summary>
/// <param name="context">Контекст базы данных</param>
public sealed class EfRestaurantRepository(FoodDeliveryDbContext context)
    : EfRepositoryBase<Restaurant>(context, x => x.Id), IRestaurantRepository;