namespace AutoService.Domain;

/// <summary>Запись нарушает ограничение хранилища или изменилась во время операции.</summary>
/// <param name="message">Описание конфликта.</param>
/// <param name="innerException">Причина конфликта в хранилище.</param>
public sealed class RepositoryConflictException(string message, Exception innerException) : Exception(message, innerException);
