namespace FitnessGym.Application.Exceptions;

/// <summary>
/// Исключение, возникающее при неудачной аутентификации
/// </summary>
public class UnauthorizedException(string message) : Exception(message);
