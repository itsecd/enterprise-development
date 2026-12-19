namespace FoodDelivery.Contracts;

/// <summary>
/// Данные позиции заказа.
/// </summary>
/// <param name="OrderId">Идентификатор заказа.</param>
/// <param name="DishId">Идентификатор блюда.</param>
/// <param name="Quantity">Количество единиц блюда в позиции.</param>
/// <param name="UnitPrice">Цена одной единицы блюда.</param>
public record OrderItemCreateUpdateDto(int OrderId, int DishId, int Quantity, decimal UnitPrice);
