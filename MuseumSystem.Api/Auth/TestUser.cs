namespace MuseumSystem.Api.Auth;

/// <summary>
/// Модель тестового пользователя для загрузки из конфигурации
/// </summary>
public class TestUser
{
    /// <summary>
    /// Логин пользователя
    /// </summary>
    public required string Username { get; set; }

    /// <summary>
    /// Пароль пользователя в открытом виде (хэш при регистрации)
    /// </summary>
    public required string Password { get; set; }
}
