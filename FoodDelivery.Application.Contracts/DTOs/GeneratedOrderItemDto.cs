namespace FoodDelivery.Application.Contracts.DTOs;

/// <summary>
/// Позиция сгенерированного заказа
/// </summary>
/// <param name="DishId">Идентификатор блюда</param>
/// <param name="Quantity">Количество порций блюда</param>
public sealed record GeneratedOrderItemDto(int DishId, int Quantity);
