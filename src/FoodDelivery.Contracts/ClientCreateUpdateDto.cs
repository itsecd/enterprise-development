namespace FoodDelivery.Contracts;

/// <summary>
/// Данные клиента.
/// </summary>
/// <param name="FullName">Полное имя клиента.</param>
/// <param name="PhoneNumber">Номер телефона клиента.</param>
/// <param name="DeliveryAddress">Адрес доставки.</param>
public record ClientCreateUpdateDto(string FullName, string PhoneNumber, string DeliveryAddress);
