using FitnessGym.Domain.Entities;
using FitnessGym.Domain.Interfaces;
using FitnessGym.Infrastructure.EFCore.Data;
using Microsoft.EntityFrameworkCore;

namespace FitnessGym.Infrastructure.EFCore.Repositories;

/// <summary>
/// Репозиторий тренеров фитнес-клуба
/// </summary>
public class TrainerRepository(FitnessGymDbContext context)
    : EfRepository<Trainer>(context), ITrainerRepository
{
    /// <summary>
    /// Загружает тренеров вместе со специализациями
    /// </summary>
    protected override IQueryable<Trainer> Query() => base.Query().Include(t => t.Specialization);
}
