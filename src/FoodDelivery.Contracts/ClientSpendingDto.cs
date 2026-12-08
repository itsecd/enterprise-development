namespace FoodDelivery.Contracts;

/// <summary>
/// Расходы клиента.
/// </summary>
/// <param name="ClientId">Идентификатор клиента.</param>
/// <param name="TotalSpent">Суммарная стоимость заказов клиента.</param>
public record ClientSpendingDto(int ClientId, decimal TotalSpent);
