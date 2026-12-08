using FitnessGym.Domain.Entities;
using FitnessGym.Domain.Interfaces;
using FitnessGym.Infrastructure.EFCore.Data;

namespace FitnessGym.Infrastructure.EFCore.Repositories;

/// <summary>
/// Репозиторий клиентов фитнес-клуба
/// </summary>
public class ClientRepository(FitnessGymDbContext context)
    : EfRepository<Client>(context), IClientRepository;
