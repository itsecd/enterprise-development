namespace FoodDelivery.Contracts;

/// <summary>
/// Данные клиента.
/// </summary>
/// <param name="Id">Идентификатор записи.</param>
/// <param name="FullName">Полное имя клиента.</param>
/// <param name="PhoneNumber">Номер телефона клиента.</param>
/// <param name="DeliveryAddress">Адрес доставки.</param>
public record ClientDto(int Id, string FullName, string PhoneNumber, string DeliveryAddress);
