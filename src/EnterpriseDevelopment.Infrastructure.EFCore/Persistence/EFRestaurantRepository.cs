using EnterpriseDevelopment.Infrastructure.EFCore.Persistence;
using EnterpriseDevelopment.Application.Repositories;
using EnterpriseDevelopment.Domain.Entities;

namespace EnterpriseDevelopment.Infrastructure.EFCore.Persistence;

/// <summary>
/// Репозиторий ресторанов на основе Entity Framework Core
/// </summary>
public class EfRestaurantRepository(ApplicationDbContext context)
    : EfRepository<Restaurant>(context), IRestaurantRepository;
