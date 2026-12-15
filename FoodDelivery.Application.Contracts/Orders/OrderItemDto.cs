using FoodDelivery.Application.Contracts.Dishes;

namespace FoodDelivery.Application.Contracts.Orders;

/// <summary>
/// Выходной DTO позиции в заказе.
/// </summary>
public class OrderItemDto : IHasId<int>
{
    /// <summary>
    /// Идентификатор позиции заказа.
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Идентификатор заказа, которому принадлежит позиция.
    /// </summary>
    public int OrderId { get; set; }

    /// <summary>
    /// Идентификатор блюда.
    /// </summary>
    public int DishId { get; set; }

    /// <summary>
    /// Информация о заказанном блюде.
    /// </summary>
    public required DishDto Dish { get; set; }

    /// <summary>
    /// Количество порций блюда в позиции.
    /// </summary>
    public int Quantity { get; set; }
}
