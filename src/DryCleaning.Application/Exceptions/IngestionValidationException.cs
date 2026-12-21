namespace DryCleaning.Application.Exceptions;

/// <summary>Исключение валидации входного потока данных при импорте</summary>
/// <param name="message">Описание ошибки валидации</param>
public sealed class IngestionValidationException(string message) : Exception(message);