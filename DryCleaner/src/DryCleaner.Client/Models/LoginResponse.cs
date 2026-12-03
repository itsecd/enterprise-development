namespace DryCleaner.Client.Models;

/// <summary>
/// Ответ сервера при успешной аутентификации
/// </summary>
/// <param name="Token">JWT-токен пользователя</param>
public record LoginResponse(string Token);