namespace DryCleaning.Contracts.Dto;

/// <summary>Клиент и общая стоимость его выданных заказов.</summary>
public class TopSpenderDto
{
    /// <summary>Клиент с наибольшей суммой расходов.</summary>
    public required ClientDto Client { get; set; }
    /// <summary>Суммарная стоимость выданных заказов клиента.</summary>
    public decimal TotalSpent { get; set; }
}
