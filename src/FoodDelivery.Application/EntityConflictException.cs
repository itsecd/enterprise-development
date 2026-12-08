namespace FoodDelivery.Application;

/// <summary>
/// Удаление невозможно из-за связанных данных.
/// </summary>
/// <param name="message">Описание ошибки.</param>
public class EntityConflictException(string message) : Exception(message);
