using DryCleaner.Domain.Entities;
using DryCleaner.Domain.Models;

namespace DryCleaner.Domain.Repositories;

/// <summary>
/// Репозиторий для работы с заказами
/// </summary>
public interface IOrderRepository : IRepository<Order>
{
    /// <summary>
    /// Получить заказы в обработке
    /// </summary>
    Task<IList<Order>> GetInProgressOrdersAsync();

    /// <summary>
    /// Получить топ 5 клиентов по предметам в химчистке
    /// </summary>
    Task<IList<CustomerOrderCountResult>> GetTop5CustomersByItemsAsync(DateOnly start, DateOnly end);

    /// <summary>
    /// Получить топ 5 наиболее популярных категории
    /// </summary>
    Task<IList<CategoryOrderCountResult>> GetTop5PopularCategoriesAsync(DateOnly start, DateOnly end);

    /// <summary>
    /// Получить топ 5 наименее популярных категории
    /// </summary>
    Task<IList<CategoryOrderCountResult>> GetTop5UnpopularCategoriesAsync(DateOnly start, DateOnly end);

    /// <summary>
    /// Получить клиента с наибольшими тратами
    /// </summary>
    Task<CustomerTotalSpentResult?> GetCustomerWithMaxTotalSpentAsync();

    /// <summary>
    /// Получить клиента с наибольшим временем обработки заказа
    /// </summary>
    Task<IList<CustomerProcessingTimeResult>> GetCustomersWithLongestProcessingAsync();
}