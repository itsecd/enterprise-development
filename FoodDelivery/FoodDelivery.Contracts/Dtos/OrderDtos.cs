using System.ComponentModel.DataAnnotations;
using FoodDelivery.Domain.Enums;

namespace FoodDelivery.Contracts.Dtos;

/// <summary>
/// Чтение заказа
/// </summary>
/// <param name="Id">Идентификатор заказа</param>
/// <param name="CustomerId">Идентификатор клиента</param>
/// <param name="RestaurantId">Идентификатор ресторана</param>
/// <param name="CourierId">Идентификатор курьера</param>
/// <param name="DeliveryAddress">Адрес доставки</param>
/// <param name="OrderTime">Время оформления заказа</param>
/// <param name="DeliveryTime">Время доставки заказа</param>
/// <param name="TotalAmount">Общая сумма заказа</param>
/// <param name="Status">Статус заказа</param>
/// <param name="PaymentMethod">Способ оплаты заказа</param>
/// <param name="Comment">Комментарий к заказу</param>
public sealed record OrderDto(
    int Id,
    int CustomerId,
    int RestaurantId,
    int? CourierId,
    string DeliveryAddress,
    DateTime OrderTime,
    DateTime DeliveryTime,
    decimal TotalAmount,
    OrderStatus Status,
    PaymentMethod PaymentMethod,
    string? Comment);

/// <summary>
/// Создание или обновления заказа
/// </summary>
/// <param name="CustomerId">Идентификатор клиента</param>
/// <param name="RestaurantId">Идентификатор ресторана</param>
/// <param name="CourierId">Идентификатор курьера</param>
/// <param name="DeliveryAddress">Адрес доставки</param>
/// <param name="OrderTime">Время оформления заказа</param>
/// <param name="DeliveryTime">Время доставки заказа</param>
/// <param name="TotalAmount">Общая сумма заказа</param>
/// <param name="Status">Статус заказа</param>
/// <param name="PaymentMethod">Способ оплаты заказа</param>
/// <param name="Comment">Комментарий к заказу</param>
public sealed record CreateOrderDto(
    [Range(1, int.MaxValue)] int CustomerId,
    [Range(1, int.MaxValue)] int RestaurantId,
    [Range(1, int.MaxValue)] int? CourierId,
    [Required, MaxLength(250)] string DeliveryAddress,
    DateTime OrderTime,
    DateTime DeliveryTime,
    [Range(0.01, 10000000)] decimal TotalAmount,
    [EnumDataType(typeof(OrderStatus))] OrderStatus Status = OrderStatus.New,
    [EnumDataType(typeof(PaymentMethod))] PaymentMethod PaymentMethod = PaymentMethod.Cash,
    [MaxLength(500)] string? Comment = null);