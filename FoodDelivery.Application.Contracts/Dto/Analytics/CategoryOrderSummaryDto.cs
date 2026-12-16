namespace FoodDelivery.Application.Contracts.Dto.Analytics;

/// <summary>
/// DTO сводной информации о заказах по категории блюд за период
/// </summary>
public class CategoryOrderSummaryDto
{
    /// <summary>
    /// Идентификатор категории блюд
    /// </summary>
    public int CategoryId { get; set; }

    /// <summary>
    /// Наименование категории блюд
    /// </summary>
    public required string CategoryName { get; set; }

    /// <summary>
    /// Количество заказов с блюдами данной категории
    /// </summary>
    public int OrderCount { get; set; }

    /// <summary>
    /// Общая сумма заказов
    /// </summary>
    public decimal TotalAmount { get; set; }

    /// <summary>
    /// Средняя сумма заказа
    /// </summary>
    public decimal AverageAmount { get; set; }
}
