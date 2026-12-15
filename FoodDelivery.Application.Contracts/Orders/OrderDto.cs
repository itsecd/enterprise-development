using FoodDelivery.Application.Contracts.Clients;
using FoodDelivery.Application.Contracts.Restaurants;

namespace FoodDelivery.Application.Contracts.Orders;

/// <summary>
/// Выходной DTO заказа.
/// </summary>
public class OrderDto : IHasId<int>
{
    /// <summary>
    /// Идентификатор заказа.
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Дата и время приготовления заказа.
    /// </summary>
    public DateTime CookedAt { get; set; }

    /// <summary>
    /// Дата и время доставки заказа.
    /// </summary>
    public DateTime? DeliveredAt { get; set; }

    /// <summary>
    /// Идентификатор клиента.
    /// </summary>
    public int ClientId { get; set; }

    /// <summary>
    /// Информация о клиенте.
    /// </summary>
    public required ClientDto Client { get; set; }

    /// <summary>
    /// Идентификатор ресторана.
    /// </summary>
    public int RestaurantId { get; set; }

    /// <summary>
    /// Информация о ресторане.
    /// </summary>
    public required RestaurantDto Restaurant { get; set; }

    /// <summary>
    /// Список позиций заказа.
    /// </summary>
    public List<OrderItemDto> Items { get; set; } = [];

    /// <summary>
    /// Общая стоимость заказа.
    /// </summary>
    public decimal TotalAmount { get; set; }
}
