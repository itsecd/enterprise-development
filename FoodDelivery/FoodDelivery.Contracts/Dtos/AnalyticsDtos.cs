namespace FoodDelivery.Contracts.Dtos;

/// <summary>
/// Позиция рейтинга ресторанов по числу заказов
/// </summary>
/// <param name="RestaurantId">Идентификатор ресторана</param>
/// <param name="RestaurantName">Название ресторана</param>
/// <param name="OrderCount">Количество выполненных заказов</param>
public sealed record TopRestaurantDto(int RestaurantId, string RestaurantName, int OrderCount);

/// <summary>
/// Статистика заказов по категории блюд
/// </summary>
/// <param name="CategoryName">Название категории блюд</param>
/// <param name="OrderCount">Количество заказов</param>
/// <param name="AverageAmount">Средняя сумма заказа</param>
/// <param name="TotalAmount">Общая сумма заказов</param>
public sealed record CategoryOrderSummaryDto(
    string CategoryName,
    int OrderCount,
    decimal AverageAmount,
    decimal TotalAmount);

/// <summary>
/// Данные клиента с максимальными затратами
/// </summary>
/// <param name="CustomerId">Идентификатор клиента</param>
/// <param name="CustomerName">Имя клиента</param>
/// <param name="TotalSpent">Общая сумма затрат</param>
public sealed record TopCustomerDto(int CustomerId, string CustomerName, decimal TotalSpent);