using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace DryCleaning.Infrastructure.Data;

/// <summary>
/// Фабрика для создания экземпляра <see cref="DryCleaningDbContext"/> во время разработки (при создании миграций)
/// </summary>
public class DesignTimeDbContextFactory : IDesignTimeDbContextFactory<DryCleaningDbContext>
{
    /// <summary>
    /// Создает новый экземпляр контекста базы данных с параметрами подключения для разработки
    /// </summary>
    /// <param name="args">Аргументы командной строки</param>
    /// <returns>Настроенный экземпляр <see cref="DryCleaningDbContext"/></returns>
    public DryCleaningDbContext CreateDbContext(string[] args)
    {
        var optionsBuilder = new DbContextOptionsBuilder<DryCleaningDbContext>();

        var connectionString = "Server=localhost;Database=cleaningdb;User=root;Password=admin;";

        optionsBuilder
            .UseMySql(connectionString, new MySqlServerVersion(new Version(8, 0, 36)))
            .UseSnakeCaseNamingConvention(); ;

        return new DryCleaningDbContext(optionsBuilder.Options);
    }
}
