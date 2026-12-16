namespace FoodDelivery.Application.Contracts.Dto;

/// <summary>
/// DTO позиции заказа в составе контракта заказа
/// </summary>
public class OrderContractItemDto
{
    /// <summary>
    /// Идентификатор блюда из меню
    /// </summary>
    public int DishId { get; set; }

    /// <summary>
    /// Количество единиц блюда
    /// </summary>
    public int Quantity { get; set; }

    /// <summary>
    /// Цена за единицу блюда на момент оформления
    /// </summary>
    public decimal UnitPrice { get; set; }
}
