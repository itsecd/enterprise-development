namespace FoodDelivery.Contracts.Analytics;

/// <summary>
/// Краткая сводная информация о клиенте.
/// </summary>
/// <param name="ClientId">Идентификатор клиента.</param>
/// <param name="FullName">ФИО клиента.</param>
/// <param name="Phone">Контактный номер телефона клиента.</param>
/// <param name="DeliveryAddress">Адрес доставки клиента.</param>
public record ClientSummaryDto(
    int ClientId,
    string FullName,
    string Phone,
    string DeliveryAddress);