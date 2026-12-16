using BeautySalon.Infrastructure.SqlServer;
using Microsoft.EntityFrameworkCore;

namespace BeautySalon.Tests;

/// <summary>
/// Проверки модели EF Core для SQL Server
/// </summary>
public class SalonDbContextTests
{
    /// <summary>
    /// Все изменения модели отражены в миграциях
    /// </summary>
    [Fact]
    public void ModelMatchesMigrationSnapshot()
    {
        using var context = new SalonDbContextFactory().CreateDbContext([]);

        Assert.False(context.Database.HasPendingModelChanges());
    }
}
