namespace FoodDelivery.Domain.Repositories;

/// <summary>Изменение данных нарушает ограничение хранилища</summary>
/// <param name="message">Описание конфликта</param>
/// <param name="innerException">Причина конфликта</param>
public sealed class StorageConflictException(string message, Exception innerException)
    : Exception(message, innerException);
