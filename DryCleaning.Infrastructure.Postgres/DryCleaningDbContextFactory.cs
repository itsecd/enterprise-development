using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace DryCleaning.Infrastructure.Postgres;

/// <summary>Создаёт контекст для команд dotnet ef.</summary>
public sealed class DryCleaningDbContextFactory : IDesignTimeDbContextFactory<DryCleaningDbContext>
{
    /// <inheritdoc/>
    public DryCleaningDbContext CreateDbContext(string[] args)
    {
        var connection = Environment.GetEnvironmentVariable("ConnectionStrings__drycleaning");
        if (string.IsNullOrWhiteSpace(connection))
            throw new InvalidOperationException("Отсутствует строка подключения 'drycleaning'.");

        var options = new DbContextOptionsBuilder<DryCleaningDbContext>().UseNpgsql(connection);
        return new DryCleaningDbContext(options.Options);
    }
}
