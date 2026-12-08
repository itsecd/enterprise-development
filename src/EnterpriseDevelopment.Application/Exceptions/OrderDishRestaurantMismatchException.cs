namespace EnterpriseDevelopment.Application.Exceptions;

/// <summary>
/// Ошибка валидации заказа, содержащего блюдо другого ресторана
/// </summary>
/// <param name="message">Описание ошибки</param>
public class OrderDishRestaurantMismatchException(string message) : InvalidOperationException(message);
