namespace FoodDelivery.Contracts;

/// <summary>
/// Данные позиции заказа.
/// </summary>
/// <param name="Id">Идентификатор записи.</param>
/// <param name="OrderId">Идентификатор заказа.</param>
/// <param name="DishId">Идентификатор блюда.</param>
/// <param name="Quantity">Количество единиц блюда в позиции.</param>
/// <param name="UnitPrice">Цена одной единицы блюда.</param>
public record OrderItemDto(int Id, int OrderId, int DishId, int Quantity, decimal UnitPrice)
{
    /// <summary>
    /// Стоимость позиции.
    /// </summary>
    public decimal TotalPrice => UnitPrice * Quantity;
}
