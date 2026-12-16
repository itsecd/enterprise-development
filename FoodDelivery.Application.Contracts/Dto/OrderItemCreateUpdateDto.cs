namespace FoodDelivery.Application.Contracts.Dto;

/// <summary>
/// DTO для создания или обновления позиции заказа
/// </summary>
public class OrderItemCreateUpdateDto
{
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
}
