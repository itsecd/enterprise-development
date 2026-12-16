using FoodDelivery.Domain.Enums;

namespace FoodDelivery.Application.Contracts.Dto;

/// <summary>
/// DTO заказа на доставку еды
/// </summary>
public class OrderDto
{
    /// <summary>
    /// Идентификатор заказа
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Идентификатор клиента
    /// </summary>
    public int CustomerId { get; set; }

    /// <summary>
    /// Идентификатор ресторана
    /// </summary>
    public int RestaurantId { get; set; }

    /// <summary>
    /// Идентификатор назначенного курьера
    /// </summary>
    public int? CourierId { get; set; }

    /// <summary>
    /// Дата и время оформления заказа
    /// </summary>
    public DateTime CreatedAt { get; set; }

    /// <summary>
    /// Дата и время доставки заказа
    /// </summary>
    public DateTime? DeliveredAt { get; set; }

    /// <summary>
    /// Фактическая длительность доставки
    /// </summary>
    public TimeSpan? DeliveryDuration { get; set; }

    /// <summary>
    /// Адрес доставки
    /// </summary>
    public required string DeliveryAddress { get; set; }

    /// <summary>
    /// Статус заказа
    /// </summary>
    public OrderStatus Status { get; set; }

    /// <summary>
    /// Способ оплаты
    /// </summary>
    public required PaymentMethod PaymentMethod { get; set; }

    /// <summary>
    /// Стоимость доставки
    /// </summary>
    public required decimal DeliveryFee { get; set; }

    /// <summary>
    /// Итоговая сумма заказа
    /// </summary>
    public decimal Total { get; set; }

    /// <summary>
    /// Список позиций заказа
    /// </summary>
    public List<OrderItemDto> Items { get; set; } = [];
}
