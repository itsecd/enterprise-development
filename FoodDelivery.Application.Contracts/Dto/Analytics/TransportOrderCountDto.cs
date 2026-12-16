using FoodDelivery.Domain.Enums;

namespace FoodDelivery.Application.Contracts.Dto.Analytics;

/// <summary>
/// DTO количества заказов по типу транспорта курьера
/// </summary>
public class TransportOrderCountDto
{
    /// <summary>
    /// Тип транспорта курьера
    /// </summary>
    public required TransportType Transport { get; set; }

    /// <summary>
    /// Количество заказов
    /// </summary>
    public int OrderCount { get; set; }
}
