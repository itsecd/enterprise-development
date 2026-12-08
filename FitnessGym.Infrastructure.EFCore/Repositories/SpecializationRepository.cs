using FitnessGym.Domain.Entities;
using FitnessGym.Domain.Interfaces;
using FitnessGym.Infrastructure.EFCore.Data;
using Microsoft.EntityFrameworkCore;

namespace FitnessGym.Infrastructure.EFCore.Repositories;

public class SpecializationRepository(FitnessGymDbContext context) : ISpecializationRepository
{
    public async Task<IReadOnlyList<Specialization>> GetAllAsync()
    {
        return await context.Specializations.ToListAsync();
    }

    public async Task<Specialization?> GetByIdAsync(int id)
    {
        return await context.Specializations.FindAsync(id);
    }

    public async Task<Specialization> AddAsync(Specialization entity)
    {
        await context.Specializations.AddAsync(entity);
        await context.SaveChangesAsync();
        return entity;
    }

    public async Task<bool> UpdateAsync(Specialization entity)
    {
        context.Specializations.Update(entity);
        var result = await context.SaveChangesAsync();
        return result > 0;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var spec = await context.Specializations.FindAsync(id);
        if (spec is null) return false;

        context.Specializations.Remove(spec);
        var result = await context.SaveChangesAsync();
        return result > 0;
    }
}