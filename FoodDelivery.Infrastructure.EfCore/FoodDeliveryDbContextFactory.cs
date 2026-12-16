using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace FoodDelivery.Infrastructure.EfCore;

/// <summary>
/// Фабрика создания контекста базы данных для инструментов миграций EF Core
/// </summary>
public class FoodDeliveryDbContextFactory : IDesignTimeDbContextFactory<FoodDeliveryDbContext>
{
    /// <summary>
    /// Создать экземпляр контекста базы данных
    /// </summary>
    public FoodDeliveryDbContext CreateDbContext(string[] args)
    {
        var optionsBuilder = new DbContextOptionsBuilder<FoodDeliveryDbContext>();
        var connectionString = Environment.GetEnvironmentVariable("ConnectionStrings__fooddeliverydb")
            ?? throw new InvalidOperationException("Строка подключения 'fooddeliverydb' не задана.");
        optionsBuilder.UseMySQL(connectionString);
        return new FoodDeliveryDbContext(optionsBuilder.Options);
    }
}
