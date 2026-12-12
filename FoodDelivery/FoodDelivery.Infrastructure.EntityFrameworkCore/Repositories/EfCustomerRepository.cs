using FoodDelivery.Domain.Entities;
using FoodDelivery.Domain.Interfaces;
using FoodDelivery.Infrastructure.EntityFrameworkCore.Context;

namespace FoodDelivery.Infrastructure.EntityFrameworkCore.Repositories;

/// <summary>
/// Хранилище клиентов в базе данных
/// </summary>
/// <param name="context">Контекст базы данных</param>
public sealed class EfCustomerRepository(FoodDeliveryDbContext context)
    : EfRepositoryBase<Customer>(context, x => x.Id), ICustomerRepository;