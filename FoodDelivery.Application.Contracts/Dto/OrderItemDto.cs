namespace FoodDelivery.Application.Contracts.Dto;

/// <summary>
/// DTO позиции заказа
/// </summary>
public class OrderItemDto
{
    /// <summary>
    /// Идентификатор позиции заказа
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Идентификатор заказа
    /// </summary>
    public int OrderId { get; set; }

    /// <summary>
    /// Идентификатор блюда
    /// </summary>
    public int DishId { get; set; }

    /// <summary>
    /// Количество единиц блюда
    /// </summary>
    public required int Quantity { get; set; }

    /// <summary>
    /// Цена за единицу блюда на момент заказа
    /// </summary>
    public required decimal UnitPrice { get; set; }
}
