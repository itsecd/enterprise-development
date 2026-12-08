using FitnessGym.Domain.Entities;
using FitnessGym.Domain.Interfaces;
using FitnessGym.Infrastructure.EFCore.Data;

namespace FitnessGym.Infrastructure.EFCore.Repositories;

/// <summary>
/// Репозиторий справочника специализаций
/// </summary>
public class SpecializationRepository(FitnessGymDbContext context)
    : EfRepository<Specialization>(context), ISpecializationRepository;
