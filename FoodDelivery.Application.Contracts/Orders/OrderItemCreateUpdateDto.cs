using System.ComponentModel.DataAnnotations;

namespace FoodDelivery.Application.Contracts.Orders;

/// <summary>
/// Входной DTO для создания и обновления позиции заказа.
/// </summary>
public class OrderItemCreateUpdateDto
{
    /// <summary>
    /// Идентификатор блюда.
    /// </summary>
    [Range(1, int.MaxValue)]
    public int DishId { get; set; }

    /// <summary>
    /// Количество порций блюда.
    /// </summary>
    [Range(1, 1000)]
    public int Quantity { get; set; }
}
