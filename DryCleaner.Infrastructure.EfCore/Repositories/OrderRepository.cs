using DryCleaner.Domain.Entities;
using DryCleaner.Domain.Repositories;
using DryCleaner.Domain.Models;
using DryCleaner.Shared.Enums;
using DryCleaner.Infrastructure.EfCore.Data;
using Microsoft.EntityFrameworkCore;

namespace DryCleaner.Infrastructure.EfCore.Repositories;

/// <summary>
/// Реализация репозитория заказов с использованием EfCore
/// </summary>
public class OrderRepository(DryCleanerDbContext context) : IOrderRepository
{
    /// <inheritdoc />
    public async Task<IList<Order>> GetAllAsync()
    {
        return await context.Orders
            .Include(o => o.Customer)
            .Include(o => o.Item)
                .ThenInclude(i => i.Category)
            .AsNoTracking()
            .ToListAsync();
    }

    /// <inheritdoc />
    public async Task<Order?> GetByIdAsync(int id)
    {
        return await context.Orders
            .Include(o => o.Customer)
            .Include(o => o.Item)
                .ThenInclude(i => i.Category)
            .FirstOrDefaultAsync(o => o.Id == id);
    }

    /// <inheritdoc />
    public async Task<Order> AddAsync(Order entity)
    {
        context.Orders.Add(entity);
        await context.SaveChangesAsync();
        return entity;
    }

    /// <inheritdoc />
    public async Task<Order?> UpdateAsync(Order entity)
    {
        var existing = await context.Orders
            .Include(o => o.Customer)
            .Include(o => o.Item).ThenInclude(i => i.Category)
            .FirstOrDefaultAsync(o => o.Id == entity.Id);

        if (existing == null) return null;

        existing.CustomerId = entity.CustomerId;
        existing.ItemId = entity.ItemId;
        existing.AcceptanceDate = entity.AcceptanceDate;
        existing.CompletionDays = entity.CompletionDays;
        existing.Status = entity.Status;

        await context.SaveChangesAsync();
        return existing;
    }

    /// <inheritdoc />
    public async Task<bool> DeleteAsync(int id)
    {
        var entity = await context.Orders.FindAsync(id);
        if (entity == null) return false;

        context.Orders.Remove(entity);
        await context.SaveChangesAsync();
        return true;
    }

    /// <inheritdoc />
    public async Task<IList<Order>> GetInProgressOrdersAsync()
    {
        return await context.Orders
            .Include(o => o.Customer)
            .Where(o => o.Status == OrderStatus.InProgress)
            .OrderBy(o => o.AcceptanceDate)
            .AsNoTracking()
            .ToListAsync();
    }

    /// <inheritdoc />
    public async Task<IList<CustomerOrderCountResult>> GetTop5CustomersByItemsAsync(DateOnly start, DateOnly end)
    {
        return await context.Orders
            .Where(o => o.AcceptanceDate >= start && o.AcceptanceDate <= end)
            .GroupBy(o => new { o.CustomerId, o.Customer.LastName, o.Customer.FirstName })
            .OrderByDescending(g => g.Count())
            .ThenBy(g => g.Key.LastName)
            .ThenBy(g => g.Key.FirstName)
            .ThenBy(g => g.Key.CustomerId)
            .Take(5)
            .Select(g => new CustomerOrderCountResult(
                g.Key.CustomerId, g.Key.LastName, g.Key.FirstName, g.Count()))
            .ToListAsync();
    }

    /// <inheritdoc />
    public Task<IList<CategoryOrderCountResult>> GetTop5PopularCategoriesAsync(DateOnly start, DateOnly end)
    {
        return GetTopCategoriesAsync(start, end, mostPopular: true);
    }

    /// <inheritdoc />
    public Task<IList<CategoryOrderCountResult>> GetTop5UnpopularCategoriesAsync(DateOnly start, DateOnly end)
    {
        return GetTopCategoriesAsync(start, end, mostPopular: false);
    }

    private async Task<IList<CategoryOrderCountResult>> GetTopCategoriesAsync(
        DateOnly start, DateOnly end, bool mostPopular)
    {
        var counts = context.Orders
            .Where(o => o.AcceptanceDate >= start && o.AcceptanceDate <= end)
            .GroupBy(o => new { o.Item.CategoryId, o.Item.Category.Name })
            .Select(g => new { g.Key.CategoryId, g.Key.Name, Count = g.Count() });

        var sorted = mostPopular
            ? counts.OrderByDescending(c => c.Count)
            : counts.OrderBy(c => c.Count);

        return await sorted
            .ThenBy(c => c.Name)
            .ThenBy(c => c.CategoryId)
            .Take(5)
            .Select(c => new CategoryOrderCountResult(c.CategoryId, c.Name, c.Count))
            .ToListAsync();
    }

    /// <inheritdoc />
    public async Task<CustomerTotalSpentResult?> GetCustomerWithMaxTotalSpentAsync()
    {
        return await context.Orders
            .GroupBy(o => new
            {
                o.CustomerId,
                o.Customer.LastName,
                o.Customer.FirstName,
                o.Customer.Patronymic
            })
            .Select(g => new
            {
                Customer = g.Key,
                TotalSpentAmount = g.Sum(o => o.Item.Category.Price)
            })
            .OrderByDescending(x => x.TotalSpentAmount)
            .ThenBy(x => x.Customer.CustomerId)
            .Select(x => new CustomerTotalSpentResult(
                x.Customer.CustomerId,
                x.Customer.LastName,
                x.Customer.FirstName,
                x.Customer.Patronymic,
                x.TotalSpentAmount))
            .FirstOrDefaultAsync();
    }

    /// <inheritdoc />
    public async Task<IList<CustomerProcessingTimeResult>> GetCustomersWithLongestProcessingAsync()
    {
        return await context.Orders
            .Where(o => o.CompletionDays == context.Orders.Max(x => (int?)x.CompletionDays))
            .Select(o => new { o.CustomerId, o.Customer.LastName, o.Customer.FirstName, o.CompletionDays })
            .Distinct()
            .OrderBy(x => x.LastName)
            .ThenBy(x => x.FirstName)
            .ThenBy(x => x.CustomerId)
            .Select(x => new CustomerProcessingTimeResult(
                x.CustomerId, x.LastName, x.FirstName, x.CompletionDays))
            .ToListAsync();
    }
}
