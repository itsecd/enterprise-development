namespace TransportCompany.Application.Exceptions;

/// <summary>
/// Исключение, возникающее при нарушении правил валидации предметной области
/// </summary>
public class BusinessValidationException(string message) : Exception(message);