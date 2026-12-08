using FitnessGym.Domain.Entities;

namespace FitnessGym.Domain.Interfaces;

/// <summary>
/// Интерфейс репозитория для работы с учётными записями
/// </summary>
public interface IUserRepository : IRepository<User>
{
    /// <summary>
    /// Получить пользователя по имени
    /// </summary>
    /// <param name="username">Имя пользователя</param>
    public Task<User?> GetByUsernameAsync(string username);
}
