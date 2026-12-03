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
        optionsBuilder.UseMySQL("server=localhost;port=3306;database=fooddeliverydb;user=root;");
        return new FoodDeliveryDbContext(optionsBuilder.Options);
    }
}
