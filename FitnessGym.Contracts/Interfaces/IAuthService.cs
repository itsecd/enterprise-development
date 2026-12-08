using FitnessGym.Contracts.Auth;

namespace FitnessGym.Contracts.Interfaces;

/// <summary>
/// Сервис аутентификации пользователей
/// </summary>
public interface IAuthService
{
    /// <summary>
    /// Проверить учётные данные и получить JWT-токен
    /// </summary>
    /// <param name="request">Логин и пароль</param>
    /// <returns>Токен доступа.</returns>
    public Task<LoginResponse> LoginAsync(LoginRequest request);
}
