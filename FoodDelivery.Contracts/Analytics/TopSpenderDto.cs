namespace FoodDelivery.Contracts.Analytics;

/// <summary>
/// DTO клиента с общей суммой его расходов.
/// </summary>
/// <param name="ClientId">Идентификатор клиента.</param>
/// <param name="FullName">ФИО клиента.</param>
/// <param name="TotalSpent">Общая сумма расходов клиента на заказы.</param>
public record TopSpenderDto(int ClientId, string FullName, decimal TotalSpent);