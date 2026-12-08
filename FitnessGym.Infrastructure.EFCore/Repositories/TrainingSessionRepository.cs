using FitnessGym.Domain.Entities;
using FitnessGym.Domain.Interfaces;
using FitnessGym.Infrastructure.EFCore.Data;
using Microsoft.EntityFrameworkCore;

namespace FitnessGym.Infrastructure.EFCore.Repositories;

public class TrainingSessionRepository(FitnessGymDbContext context) : ITrainingSessionRepository
{
    public async Task<IReadOnlyList<TrainingSession>> GetAllAsync()
    {
        return await context.TrainingSessions.ToListAsync();
    }

    public async Task<TrainingSession?> GetByIdAsync(int id)
    {
        return await context.TrainingSessions.FindAsync(id);
    }

    public async Task<TrainingSession> AddAsync(TrainingSession entity)
    {
        await context.TrainingSessions.AddAsync(entity);
        await context.SaveChangesAsync();
        return entity;
    }

    public async Task<bool> UpdateAsync(TrainingSession entity)
    {
        context.TrainingSessions.Update(entity);
        var result = await context.SaveChangesAsync();
        return result > 0;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var session = await context.TrainingSessions.FindAsync(id);
        if (session is null) return false;

        context.TrainingSessions.Remove(session);
        var result = await context.SaveChangesAsync();
        return result > 0;
    }
}