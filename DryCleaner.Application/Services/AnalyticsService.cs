using DryCleaner.Application.Contracts.DTOs.Analytics;
using DryCleaner.Application.Contracts.Interfaces;
using DryCleaner.Domain.Repositories;
using DryCleaner.Domain.Entities;
using DryCleaner.Shared.Enums;

namespace DryCleaner.Application.Services;

/// <summary>
/// Аналитическая информация
/// </summary>
public class AnalyticsService(IOrderRepository orderRepository) : IAnalyticsService
{
    /// <inheritdoc />
    public async Task<IList<OrderInProgressDto>> GetOrdersInProgressAsync()
    {
        var orders = await orderRepository.GetInProgressOrdersAsync();

        return orders.Select(o => new OrderInProgressDto(
            o.Id,
            $"{o.Customer.LastName} {o.Customer.FirstName}",
            o.AcceptanceDate,
            o.Status.ToString()))
            .ToList();
    }

    /// <inheritdoc />
    public async Task<IList<CustomerOrderCountDto>> GetTop5CustomersByItemsAsync(DateOnly periodStart, DateOnly periodEnd)
    {
        var results = await orderRepository.GetTop5CustomersByItemsAsync(periodStart, periodEnd);

        return results.Select(r => new CustomerOrderCountDto(
            r.CustomerId,
            $"{r.LastName} {r.FirstName}",
            r.OrderCount))
            .ToList();
    }

    /// <inheritdoc />
    public async Task<IList<OrderProcessingTimeDto>> GetCustomersWithLongestProcessingAsync()
    {
        var results = await orderRepository.GetCustomersWithLongestProcessingAsync();

        return results.Select(r => new OrderProcessingTimeDto(
            r.CustomerId,
            $"{r.LastName} {r.FirstName}",
            r.CompletionDays))
            .ToList();
    }

    /// <inheritdoc />
    public async Task<IList<CategoryPopularityDto>> GetTop5PopularCategoriesAsync(DateOnly start, DateOnly end)
    {
        var results = await orderRepository.GetTop5PopularCategoriesAsync(start, end);

        return results.Select(r => new CategoryPopularityDto(
            r.CategoryId,
            r.CategoryName,
            r.OrderCount))
            .ToList();
    }

    /// <inheritdoc />
    public async Task<IList<CategoryPopularityDto>> GetTop5UnpopularCategoriesAsync(DateOnly start, DateOnly end)
    {
        var results = await orderRepository.GetTop5UnpopularCategoriesAsync(start, end);

        return results.Select(r => new CategoryPopularityDto(
            r.CategoryId,
            r.CategoryName,
            r.OrderCount))
            .ToList();
    }

    /// <inheritdoc />
    public async Task<TotalSpentCustomerDto?> GetCustomerWithMaxTotalSpentAsync()
    {
        var result = await orderRepository.GetCustomerWithMaxTotalSpentAsync();

        if (result is null) return null;

        return new TotalSpentCustomerDto(
            result.CustomerId,
            result.LastName,
            result.FirstName,
            result.Patronymic,
            result.TotalSpentAmount);
    }
}