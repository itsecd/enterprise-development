using System.ComponentModel.DataAnnotations;

namespace FoodDelivery.Application.Contracts.Orders;

/// <summary>
/// Входной DTO для создания и обновления заказа.
/// </summary>
public class OrderCreateUpdateDto
{
    /// <summary>
    /// Дата и время приготовления заказа.
    /// </summary>
    [Required]
    public DateTime CookedAt { get; set; }

    /// <summary>
    /// Дата и время доставки заказа (необязательно).
    /// </summary>
    public DateTime? DeliveredAt { get; set; }

    /// <summary>
    /// Идентификатор клиента.
    /// </summary>
    [Range(1, int.MaxValue)]
    public int ClientId { get; set; }

    /// <summary>
    /// Идентификатор ресторана.
    /// </summary>
    [Range(1, int.MaxValue)]
    public int RestaurantId { get; set; }

    /// <summary>
    /// Список позиций заказа.
    /// </summary>
    [Required]
    [MinLength(1)]
    public required List<OrderItemCreateUpdateDto> Items { get; set; }
}
