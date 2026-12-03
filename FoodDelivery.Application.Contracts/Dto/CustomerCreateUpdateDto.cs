namespace FoodDelivery.Application.Contracts.Dto;

/// <summary>
/// DTO для создания или обновления клиента
/// </summary>
public class CustomerCreateUpdateDto
{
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
