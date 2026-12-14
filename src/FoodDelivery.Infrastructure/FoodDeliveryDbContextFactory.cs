using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace FoodDelivery.Infrastructure;

/// <summary>
/// Создаёт контекст для команд EF Core. Подключение требуется при применении миграций.
/// </summary>
public class FoodDeliveryDbContextFactory : IDesignTimeDbContextFactory<FoodDeliveryDbContext>
{
    /// <inheritdoc />
    public FoodDeliveryDbContext CreateDbContext(string[] args)
    {
        var connectionString = Environment.GetEnvironmentVariable("ConnectionStrings__FoodDelivery");
        var options = new DbContextOptionsBuilder<FoodDeliveryDbContext>().UseNpgsql(connectionString).Options;
        return new FoodDeliveryDbContext(options);
    }
}
