namespace FitnessGym.Application.Authentication;

/// <summary>
/// Параметры выпуска и проверки JWT-токенов
/// </summary>
public sealed class JwtSettings
{
    /// <summary>
    /// Имя секции конфигурации
    /// </summary>
    public const string SectionName = "JwtSettings";

    /// <summary>
    /// Секретный ключ подписи
    /// </summary>
    public string SecretKey { get; init; } = string.Empty;

    /// <summary>
    /// Издатель токена
    /// </summary>
    public string Issuer { get; init; } = string.Empty;

    /// <summary>
    /// Получатель токена
    /// </summary>
    public string Audience { get; init; } = string.Empty;
}
