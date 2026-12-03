using FoodDelivery.Domain.Enums;

namespace FoodDelivery.Application.Contracts.Dto;

/// <summary>
/// DTO курьера службы доставки
/// </summary>
public class CourierDto
{
    /// <summary>
    /// Идентификатор курьера
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// ФИО курьера
    /// </summary>
    public required string FullName { get; set; }

    /// <summary>
    /// Номер телефона курьера
    /// </summary>
    public required string PhoneNumber { get; set; }

    /// <summary>
    /// Тип транспорта курьера
    /// </summary>
    public required TransportType Transport { get; set; }
}
