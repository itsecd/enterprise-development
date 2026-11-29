using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace FoodDelivery.Infrastructure.EfCore;

/// <summary>
/// Фабрика контекста БД для инструментов времени разработки (EF Core Migrations).
/// </summary>
public sealed class FoodDeliveryDbContextFactory : IDesignTimeDbContextFactory<FoodDeliveryDbContext>
{
    /// <inheritdoc/>
    public FoodDeliveryDbContext CreateDbContext(string[] args)
    {
        var optionsBuilder = new DbContextOptionsBuilder<FoodDeliveryDbContext>();
        optionsBuilder.UseSqlServer(
            "Server=(localdb)\\mssqllocaldb;Database=FoodDeliveryDb;Trusted_Connection=True;TrustServerCertificate=True;");

        return new FoodDeliveryDbContext(optionsBuilder.Options);
    }
}
