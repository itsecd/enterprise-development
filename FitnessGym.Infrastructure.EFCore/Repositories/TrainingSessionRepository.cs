using FitnessGym.Domain.Entities;
using FitnessGym.Domain.Interfaces;
using FitnessGym.Infrastructure.EFCore.Data;
using Microsoft.EntityFrameworkCore;

namespace FitnessGym.Infrastructure.EFCore.Repositories;

/// <summary>
/// Репозиторий записей на персональные занятия
/// </summary>
public class TrainingSessionRepository(FitnessGymDbContext context)
    : EfRepository<TrainingSession>(context), ITrainingSessionRepository
{
    /// <summary>
    /// Загружает занятия вместе с клиентом, тренером и его специализацией
    /// </summary>
    protected override IQueryable<TrainingSession> Query() => base.Query()
        .Include(s => s.Client)
        .Include(s => s.Trainer)
        .ThenInclude(t => t.Specialization);
}
