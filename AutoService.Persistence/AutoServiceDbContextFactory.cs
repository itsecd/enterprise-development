using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace AutoService.Persistence;

/// <summary>Создаёт контекст для команд EF Core без запуска API и Aspire.</summary>
public sealed class AutoServiceDbContextFactory : IDesignTimeDbContextFactory<AutoServiceDbContext>
{
    /// <inheritdoc />
    public AutoServiceDbContext CreateDbContext(string[] args)
    {
        var options = new DbContextOptionsBuilder<AutoServiceDbContext>().UseSqlServer().Options;

        return new(options);
    }
}
