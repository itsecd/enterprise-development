namespace FitnessGym.Domain.Entities;

/// <summary>
/// Учётная запись пользователя системы
/// </summary>
public sealed class User
{
    /// <summary>
    /// Уникальный идентификатор
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Имя пользователя
    /// </summary>
    public required string Username { get; set; }

    /// <summary>
    /// Хеш пароля
    /// </summary>
    public required string PasswordHash { get; set; }
}
