namespace FoodDelivery.Contracts.Clients;

/// <summary>
/// Данные для создания или обновления клиента.
/// </summary>
/// <param name="FullName">ФИО клиента.</param>
/// <param name="Phone">Номер телефона клиента.</param>
/// <param name="DeliveryAddress">Адрес доставки клиента.</param>
public record ClientCreateUpdateDto(string FullName, string Phone, string DeliveryAddress);