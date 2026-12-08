using FitnessGym.Domain.Entities;
using FitnessGym.Domain.Interfaces;
using FitnessGym.Infrastructure.EFCore.Data;
using Microsoft.EntityFrameworkCore;

namespace FitnessGym.Infrastructure.EFCore.Repositories;

public class ClientRepository(FitnessGymDbContext context) : IClientRepository
{
    public async Task<IReadOnlyList<Client>> GetAllAsync()
    {
        return await context.Clients.ToListAsync();
    }

    public async Task<Client?> GetByIdAsync(int id)
    {
        return await context.Clients.FindAsync(id);
    }

    public async Task<Client> AddAsync(Client entity)
    {
        await context.Clients.AddAsync(entity);
        await context.SaveChangesAsync();
        return entity;
    }

    public async Task<bool> UpdateAsync(Client entity)
    {
        context.Clients.Update(entity);
        var result = await context.SaveChangesAsync();
        return result > 0;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var client = await context.Clients.FindAsync(id);
        if (client is null) return false;

        context.Clients.Remove(client);
        var result = await context.SaveChangesAsync();
        return result > 0;
    }
}