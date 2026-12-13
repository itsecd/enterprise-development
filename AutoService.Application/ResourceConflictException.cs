namespace AutoService.Application;

/// <summary>Операция конфликтует с состоянием данных.</summary>
/// <param name="message">Описание конфликта.</param>
/// <param name="innerException">Причина конфликта.</param>
public sealed class ResourceConflictException(string message, Exception innerException) : Exception(message, innerException);
