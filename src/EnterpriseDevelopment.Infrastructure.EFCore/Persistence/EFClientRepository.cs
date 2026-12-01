using EnterpriseDevelopment.Infrastructure.EFCore.Persistence;
using EnterpriseDevelopment.Application.Repositories;
using EnterpriseDevelopment.Domain.Entities;

namespace EnterpriseDevelopment.Infrastructure.EFCore.Persistence;

/// <summary>
/// Репозиторий клиентов на основе Entity Framework Core
/// </summary>
public class EfClientRepository(ApplicationDbContext context)
    : EfRepository<Client>(context), IClientRepository;
