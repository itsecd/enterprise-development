using System.ComponentModel.DataAnnotations;

namespace FoodDelivery.Contracts.Dtos;

/// <summary>
/// Модель заказа для чтения
/// </summary>
/// <param name="Id">Уникальный идентификатор заказа</param>
/// <param name="CustomerId">Идентификатор клиента</param>
/// <param name="RestaurantId">Идентификатор ресторана</param>
/// <param name="CourierId">Идентификатор курьера</param>
/// <param name="DeliveryAddress">Адрес доставки</param>
/// <param name="OrderTime">Дата и время оформления заказа</param>
/// <param name="DeliveryTime">Дата и время доставки заказа</param>
/// <param name="TotalAmount">Общая сумма заказа</param>
public sealed record OrderDto(
    int Id,
    int CustomerId,
    int RestaurantId,
    int CourierId,
    string DeliveryAddress,
    DateTime OrderTime,
    DateTime DeliveryTime,
    decimal TotalAmount);

/// <summary>
/// Модель для создания или обновления заказа
/// </summary>
/// <param name="CustomerId">Идентификатор клиента</param>
/// <param name="RestaurantId">Идентификатор ресторана</param>
/// <param name="CourierId">Идентификатор курьера</param>
/// <param name="DeliveryAddress">Адрес доставки</param>
/// <param name="OrderTime">Дата и время оформления заказа</param>
/// <param name="DeliveryTime">Дата и время доставки заказа</param>
/// <param name="TotalAmount">Общая сумма заказа</param>
public sealed record CreateOrderDto(
    [Range(1, int.MaxValue)] int CustomerId,
    [Range(1, int.MaxValue)] int RestaurantId,
    [Range(1, int.MaxValue)] int CourierId,
    [Required, MaxLength(250)] string DeliveryAddress,
    DateTime OrderTime,
    DateTime DeliveryTime,
    [Range(0.01, 10000000)] decimal TotalAmount);