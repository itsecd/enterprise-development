namespace TransportCompany.Application.Exceptions;

/// <summary>
/// Исключение, возникающее при конфликте состояния или нарушении уникальности данных
/// </summary>
public class ConflictException(string message) : Exception(message);