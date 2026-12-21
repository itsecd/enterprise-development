using DryCleaning.Domain.Entities;
using DryCleaning.Domain.Interfaces;
using DryCleaning.Infrastructure.Data;

namespace DryCleaning.Infrastructure.Repositories.PostgreSql;

/// <summary>Реализация пакетного сохранения данных в PostgreSQL через EF Core</summary>
/// <param name="dbContext">Контекст базы данных</param>
public sealed class PostgreSqlIngestionRepository(DryCleaningDbContext dbContext) : IIngestionRepository
{
    /// <inheritdoc />
    public async Task SaveBatchAsync(
        IReadOnlyCollection<ItemCategory> categories,
        IReadOnlyCollection<Customer> customers,
        IReadOnlyCollection<Item> items,
        IReadOnlyCollection<Order> orders,
        CancellationToken cancellationToken = default)
    {
        dbContext.Categories.AddRange(categories);
        dbContext.Customers.AddRange(customers);
        dbContext.Items.AddRange(items);
        dbContext.Orders.AddRange(orders);

        await dbContext.SaveChangesAsync(cancellationToken);
    }
}