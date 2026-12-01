using System.Collections.Concurrent;
using System.Security.Cryptography;
using System.Text;

namespace MuseumSystem.Api.Auth;

/// <summary>
/// Потокобезопасное хранилище пользователей на основе хэш-таблицы.
/// Пароли хранятся в виде SHA-256.
/// </summary>
public class HashTableUserStore
{
    private readonly ConcurrentDictionary<string, string> _users = new();

    /// <summary>
    /// Создает хранилище и загружает тестовых пользователей из конфигурации
    /// </summary>
    /// <param name="configuration">Конфигурация приложения</param>
    public HashTableUserStore(IConfiguration configuration)
    {
        var testUsers = configuration.GetSection("TestUsers").Get<List<TestUser>>();
        if (testUsers != null)
        {
            foreach (var user in testUsers)
            {
                Register(user.Username, user.Password);
            }
        }
    }

    /// <summary>
    /// Добавляет пользователя или перезаписывает пароль существующего
    /// </summary>
    /// <param name="username">Логин пользователя</param>
    /// <param name="password">Пароль в открытом виде</param>
    public void Register(string username, string password)
    {
        var hash = HashPassword(password);
        _users[username] = hash;
    }

    /// <summary>
    /// Регистрирует нового пользователя, если логин еще не занят
    /// </summary>
    /// <param name="username">Логин пользователя</param>
    /// <param name="password">Пароль в открытом виде</param>
    /// <returns>True, если пользователь добавлен, иначе False</returns>
    public bool TryRegister(string username, string password)
    {
        var hash = HashPassword(password);
        // Вернет false, если пользователь с таким логином уже есть
        return _users.TryAdd(username, hash);
    }

    /// <summary>
    /// Проверяет соответствие логина и пароля
    /// </summary>
    /// <param name="username">Логин пользователя</param>
    /// <param name="password">Пароль в открытом виде</param>
    /// <returns>True, если пара верна, иначе False</returns>
    public bool Validate(string username, string password)
    {
        if (!_users.TryGetValue(username, out var storedHash))
            return false;

        return storedHash == HashPassword(password);
    }

    private static string HashPassword(string password)
    {
        var bytes = SHA256.HashData(Encoding.UTF8.GetBytes(password));
        return Convert.ToBase64String(bytes);
    }
}