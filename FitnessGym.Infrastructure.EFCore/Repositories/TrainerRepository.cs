using FitnessGym.Domain.Entities;
using FitnessGym.Domain.Interfaces;
using FitnessGym.Infrastructure.EFCore.Data;
using Microsoft.EntityFrameworkCore;

namespace FitnessGym.Infrastructure.EFCore.Repositories;

public class TrainerRepository(FitnessGymDbContext context) : ITrainerRepository
{
    public async Task<IReadOnlyList<Trainer>> GetAllAsync()
    {
        return await context.Trainers.ToListAsync();
    }

    public async Task<Trainer?> GetByIdAsync(int id)
    {
        return await context.Trainers.FindAsync(id);
    }

    public async Task<Trainer> AddAsync(Trainer entity)
    {
        await context.Trainers.AddAsync(entity);
        await context.SaveChangesAsync();
        return entity;
    }

    public async Task<bool> UpdateAsync(Trainer entity)
    {
        context.Trainers.Update(entity);
        var result = await context.SaveChangesAsync();
        return result > 0;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var trainer = await context.Trainers.FindAsync(id);
        if (trainer is null) return false;

        context.Trainers.Remove(trainer);
        var result = await context.SaveChangesAsync();
        return result > 0;
    }
}