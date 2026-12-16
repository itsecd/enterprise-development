using System.Globalization;
using FoodDelivery.Domain.Enums;

namespace FoodDelivery.Client.Models;

/// <summary>
/// Вспомогательный класс для форматирования перечислений, сумм и длительности в интерфейсе
/// </summary>
public static class DisplayFormatter
{
    private static readonly CultureInfo _ruCulture = CultureInfo.GetCultureInfo("ru-RU");

    /// <summary>
    /// Текстовое представление статуса заказа
    /// </summary>
    public static string OrderStatusName(OrderStatus status)
    {
        return status switch
        {
            OrderStatus.Created => "Создан",
            OrderStatus.Preparing => "Готовится",
            OrderStatus.Delivering => "Доставляется",
            OrderStatus.Delivered => "Доставлен",
            OrderStatus.Cancelled => "Отменён",
            _ => status.ToString()
        };
    }

    /// <summary>
    /// CSS-класс бейджа для статуса заказа
    /// </summary>
    public static string OrderStatusBadgeClass(OrderStatus status)
    {
        return status switch
        {
            OrderStatus.Created => "badge badge-created",
            OrderStatus.Preparing => "badge badge-preparing",
            OrderStatus.Delivering => "badge badge-delivering",
            OrderStatus.Delivered => "badge badge-delivered",
            OrderStatus.Cancelled => "badge badge-cancelled",
            _ => "badge"
        };
    }

    /// <summary>
    /// Текстовое представление способа оплаты
    /// </summary>
    public static string PaymentMethodName(PaymentMethod method)
    {
        return method switch
        {
            PaymentMethod.Cash => "Наличные",
            PaymentMethod.Card => "Карта",
            PaymentMethod.Online => "Онлайн",
            _ => method.ToString()
        };
    }

    /// <summary>
    /// Текстовое представление типа транспорта курьера
    /// </summary>
    public static string TransportTypeName(TransportType transport)
    {
        return transport switch
        {
            TransportType.Bicycle => "Велосипед",
            TransportType.Car => "Автомобиль",
            TransportType.Foot => "Пешком",
            TransportType.Scooter => "Самокат",
            _ => transport.ToString()
        };
    }

    /// <summary>
    /// Форматирование денежной суммы в рублях
    /// </summary>
    public static string Currency(decimal amount)
    {
        return $"{amount.ToString("N2", _ruCulture)} ₽";
    }

    /// <summary>
    /// Форматирование длительности доставки
    /// </summary>
    public static string Duration(TimeSpan? duration)
    {
        if (!duration.HasValue)
        {
            return "—";
        }

        var totalMinutes = (int)Math.Round(duration.Value.TotalMinutes);
        return $"{totalMinutes} мин";
    }
}
