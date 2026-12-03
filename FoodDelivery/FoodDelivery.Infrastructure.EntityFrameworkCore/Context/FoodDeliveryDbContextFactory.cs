using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace FoodDelivery.Infrastructure.EntityFrameworkCore.Context;

/// <summary>
/// Создаёт контекст базы данных для работы с миграциями
/// </summary>
public class FoodDeliveryDbContextFactory
    : IDesignTimeDbContextFactory<FoodDeliveryDbContext>
{
    /// <summary>
    /// Создаёт экземпляр контекста базы данных
    /// </summary>
    /// <param name="args">Аргументы командной строки</param>
    /// <returns>Контекст базы данных</returns>
    public FoodDeliveryDbContext CreateDbContext(string[] args)
    {
        var connectionString =
            Environment.GetEnvironmentVariable("ConnectionStrings__food-delivery-db")
            ?? "Server=localhost;Database=food_delivery;User=root;";

        var options = new DbContextOptionsBuilder<FoodDeliveryDbContext>()
            .UseMySql(
                connectionString,
                new MySqlServerVersion(new Version(8, 4, 0)))
            .Options;

        return new FoodDeliveryDbContext(options);
    }
}