namespace FoodDelivery.Contracts.Clients;

/// <summary>
/// Информация о клиенте службы доставки.
/// </summary>
/// <param name="Id">Идентификатор клиента.</param>
/// <param name="FullName">ФИО клиента.</param>
/// <param name="Phone">Номер телефона клиента.</param>
/// <param name="DeliveryAddress">Адрес доставки клиента.</param>
public record ClientDto(int Id, string FullName, string Phone, string DeliveryAddress);