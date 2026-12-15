namespace FoodDelivery.Application.Contracts.Analytics;

/// <summary>
/// Аналитический DTO сводной статистики заказов по категории блюд за период.
/// </summary>
public class CategorySummaryDto
{
    /// <summary>
    /// Идентификатор категории блюд.
    /// </summary>
    public int CategoryId { get; set; }

    /// <summary>
    /// Название категории блюд.
    /// </summary>
    public required string CategoryName { get; set; }

    /// <summary>
    /// Количество уникальных заказов с блюдами данной категории.
    /// </summary>
    public int OrderCount { get; set; }

    /// <summary>
    /// Общая сумма заказов по данной категории.
    /// </summary>
    public decimal TotalCategorySum { get; set; }

    /// <summary>
    /// Средняя сумма заказа по данной категории.
    /// </summary>
    public decimal AverageCategoryAmount { get; set; }
}
