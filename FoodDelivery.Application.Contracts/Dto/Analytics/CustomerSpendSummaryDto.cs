namespace FoodDelivery.Application.Contracts.Dto.Analytics;

/// <summary>
/// DTO информации о клиенте и общей сумме его заказов
/// </summary>
public class CustomerSpendSummaryDto
{
    /// <summary>
    /// Идентификатор клиента
    /// </summary>
    public int CustomerId { get; set; }

    /// <summary>
    /// ФИО клиента
    /// </summary>
    public required string FullName { get; set; }

    /// <summary>
    /// Номер телефона клиента
    /// </summary>
    public required string PhoneNumber { get; set; }

    /// <summary>
    /// Общая сумма потраченных средств на заказы
    /// </summary>
    public decimal TotalSpent { get; set; }
}
