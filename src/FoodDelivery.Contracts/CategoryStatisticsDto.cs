namespace FoodDelivery.Contracts;

/// <summary>
/// Статистика заказов по категории.
/// </summary>
/// <param name="CategoryId">Идентификатор категории блюд.</param>
/// <param name="CategoryName">Название категории блюд.</param>
/// <param name="OrderCount">Количество заказов.</param>
/// <param name="AverageOrderAmount">Средняя полная стоимость заказа.</param>
/// <param name="TotalOrderAmount">Сумма полных стоимостей заказов.</param>
public record CategoryStatisticsDto(
    int CategoryId,
    string CategoryName,
    int OrderCount,
    decimal AverageOrderAmount,
    decimal TotalOrderAmount);
