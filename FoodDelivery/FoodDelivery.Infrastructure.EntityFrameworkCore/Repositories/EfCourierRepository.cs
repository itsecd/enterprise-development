using FoodDelivery.Domain.Entities;
using FoodDelivery.Domain.Interfaces;
using FoodDelivery.Infrastructure.EntityFrameworkCore.Context;

namespace FoodDelivery.Infrastructure.EntityFrameworkCore.Repositories;

/// <summary>
/// Хранилище курьеров в базе данных
/// </summary>
/// <param name="context">Контекст базы данных</param>
public sealed class EfCourierRepository(FoodDeliveryDbContext context)
    : EfRepositoryBase<Courier>(context, x => x.Id), ICourierRepository;