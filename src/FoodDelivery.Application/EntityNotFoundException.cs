namespace FoodDelivery.Application;

/// <summary>
/// Сущность не найдена.
/// </summary>
/// <param name="message">Описание ошибки.</param>
public class EntityNotFoundException(string message) : Exception(message);
