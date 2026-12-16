namespace FoodDelivery.Application.Contracts.Dto;

/// <summary>
/// DTO клиента службы доставки
/// </summary>
public class CustomerDto
{
    /// <summary>
    /// Идентификатор клиента
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// ФИО клиента
    /// </summary>
    public required string FullName { get; set; }

    /// <summary>
    /// Номер телефона клиента
    /// </summary>
    public required string PhoneNumber { get; set; }

    /// <summary>
    /// Адрес доставки клиента
    /// </summary>
    public required string Address { get; set; }
}
