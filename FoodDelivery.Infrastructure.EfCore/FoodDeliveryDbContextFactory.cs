using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace FoodDelivery.Infrastructure.EfCore;

/// <summary>
/// Фабрика контекста базы данных для создания миграций EF Core (MS SQL Server) во время разработки.
/// </summary>
public class FoodDeliveryDbContextFactory : IDesignTimeDbContextFactory<FoodDeliveryDbContext>
{
    /// <inheritdoc />
    public FoodDeliveryDbContext CreateDbContext(string[] args)
    {
        var optionsBuilder = new DbContextOptionsBuilder<FoodDeliveryDbContext>();
        optionsBuilder
            .UseSqlServer("Server=localhost,2433;Database=food-delivery-db;User Id=sa;Password=YourStrong!Passw0rd;TrustServerCertificate=True")
            .UseLazyLoadingProxies();

        return new FoodDeliveryDbContext(optionsBuilder.Options);
    }
}
