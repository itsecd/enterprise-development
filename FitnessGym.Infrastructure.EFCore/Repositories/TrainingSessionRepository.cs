using FitnessGym.Domain.Entities;
using FitnessGym.Domain.Interfaces;
using FitnessGym.Infrastructure.EFCore.Data;

namespace FitnessGym.Infrastructure.EFCore.Repositories;

/// <summary>
/// Репозиторий записей на персональные занятия
/// </summary>
public class TrainingSessionRepository(FitnessGymDbContext context)
    : EfRepository<TrainingSession>(context), ITrainingSessionRepository;
