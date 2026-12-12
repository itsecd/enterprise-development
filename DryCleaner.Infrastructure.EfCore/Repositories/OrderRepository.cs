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

        context.Entry(existing).CurrentValues.SetValues(entity);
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
            .GroupBy(o => o.CustomerId)
            .Select(g => new CustomerOrderCountResult(
                g.Key,
                g.First().Customer.LastName + " " + g.First().Customer.FirstName,
                g.Count()
            ))
            .OrderByDescending(x => x.OrderCount)
            .ThenBy(x => x.CustomerName)
            .Take(5)
            .AsNoTracking()
            .ToListAsync();
    }

    /// <inheritdoc />
    public async Task<IList<CategoryOrderCountResult>> GetTop5PopularCategoriesAsync(DateOnly start, DateOnly end)
    {
        return await context.Orders
            .Where(o => o.AcceptanceDate >= start && o.AcceptanceDate <= end)
            .GroupBy(o => o.Item.CategoryId)
            .Select(g => new CategoryOrderCountResult(
                g.Key,
                g.First().Item.Category.Name,
                g.Count()
            ))
            .OrderByDescending(x => x.OrderCount)
            .ThenBy(x => x.CategoryName)
            .Take(5)
            .AsNoTracking()
            .ToListAsync();
    }

    /// <inheritdoc />
    public async Task<IList<CategoryOrderCountResult>> GetTop5UnpopularCategoriesAsync(DateOnly start, DateOnly end)
    {
        return await context.Orders
            .Where(o => o.AcceptanceDate >= start && o.AcceptanceDate <= end)
            .GroupBy(o => o.Item.CategoryId)
            .Select(g => new CategoryOrderCountResult(
                g.Key,
                g.First().Item.Category.Name,
                g.Count()
            ))
            .Where(x => x.OrderCount > 0)
            .OrderBy(x => x.OrderCount)
            .ThenBy(x => x.CategoryName)
            .Take(5)
            .AsNoTracking()
            .ToListAsync();
    }

    /// <inheritdoc />
    public async Task<CustomerTotalSpentResult?> GetCustomerWithMaxTotalSpentAsync()
    {
        return await context.Orders
            .GroupBy(o => o.CustomerId)
            .Select(g => new CustomerTotalSpentResult(
                g.Key,
                g.First().Customer.LastName + " " + g.First().Customer.FirstName,
                g.First().Customer.Patronymic,
                g.Sum(o => o.Item.Category.Price)
            ))
            .OrderByDescending(x => x.TotalSpentAmount)
            .AsNoTracking()
            .FirstOrDefaultAsync();
    }

    /// <inheritdoc />
    public async Task<IList<CustomerProcessingTimeResult>> GetCustomersWithLongestProcessingAsync()
    {
        if (!await context.Orders.AnyAsync())
        {
            return new List<CustomerProcessingTimeResult>();
        }

        var maxDays = await context.Orders.MaxAsync(o => o.CompletionDays);

        return await context.Orders
            .Where(o => o.CompletionDays == maxDays)
            .Select(o => new CustomerProcessingTimeResult(
                o.Customer.Id,
                o.Customer.LastName + " " + o.Customer.FirstName,
                maxDays
            ))
            .Distinct()
            .OrderBy(x => x.CustomerName)
            .AsNoTracking()
            .ToListAsync();
    }
}