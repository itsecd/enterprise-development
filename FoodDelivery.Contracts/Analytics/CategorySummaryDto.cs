namespace FoodDelivery.Contracts.Analytics;

/// <summary>
/// Сводная статистика заказов по категории блюд.
/// </summary>
/// <param name="CategoryId">Идентификатор категории блюд.</param>
/// <param name="CategoryName">Название категории блюд.</param>
/// <param name="OrderCount">Количество заказов по данной категории.</param>
/// <param name="AverageOrderPrice">Средняя стоимость заказа по категории.</param>
/// <param name="TotalOrderPrice">Общая сумма заказов по категории.</param>
public record CategorySummaryDto(
    int CategoryId,
    string CategoryName,
    int OrderCount,
    decimal AverageOrderPrice,
    decimal TotalOrderPrice);