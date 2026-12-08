using FitnessGym.Domain.Entities;
using FitnessGym.Domain.Interfaces;
using FitnessGym.Infrastructure.EFCore.Data;
using Microsoft.EntityFrameworkCore;

namespace FitnessGym.Infrastructure.EFCore.Repositories;

/// <summary>
/// Репозиторий учётных записей пользователей
/// </summary>
public class UserRepository(FitnessGymDbContext context)
    : EfRepository<User>(context), IUserRepository
{
    /// <summary>
    /// Получить пользователя по имени
    /// </summary>
    public async Task<User?> GetByUsernameAsync(string username)
    {
        return await Query().FirstOrDefaultAsync(user => user.Username == username);
    }
}
