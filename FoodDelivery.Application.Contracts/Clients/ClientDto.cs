namespace FoodDelivery.Application.Contracts.Clients;

/// <summary>
/// Выходной DTO клиента службы доставки.
/// </summary>
public class ClientDto : IHasId<int>
{
    /// <summary>
    /// Идентификатор клиента.
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// ФИО клиента.
    /// </summary>
    public required string FullName { get; set; }

    /// <summary>
    /// Контактный телефон клиента.
    /// </summary>
    public required string Phone { get; set; }

    /// <summary>
    /// Адрес доставки клиента.
    /// </summary>
    public required string DeliveryAddress { get; set; }
}
