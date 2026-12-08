using FoodDelivery.Application.Contracts.Clients;

namespace FoodDelivery.Application.Contracts.Analytics;

/// <summary>
/// Аналитический DTO клиента с наибольшей общей суммой заказов.
/// </summary>
public class TopSpendingClientDto
{
    /// <summary>
    /// Информация о клиенте.
    /// </summary>
    public required ClientDto Client { get; set; }

    /// <summary>
    /// Общая сумма, потраченная клиентом за всё время.
    /// </summary>
    public decimal TotalSpent { get; set; }
}
