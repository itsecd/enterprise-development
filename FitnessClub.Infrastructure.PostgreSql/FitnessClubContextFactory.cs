using Microsoft.EntityFrameworkCore;
using Npgsql;
using FitnessClub.Domain;
using Microsoft.EntityFrameworkCore.Design;

namespace FitnessClub.Infrastructure.PostgreSql;

/// <summary>
/// Создаёт контекст для команд миграции EF Core.
/// </summary>
public class FitnessClubContextFactory : IDesignTimeDbContextFactory<FitnessClubContext>
{
    /// <inheritdoc />
    public FitnessClubContext CreateDbContext(string[] args)
    {
        var connection = Environment.GetEnvironmentVariable("ConnectionStrings__fitnessclub")
            ?? "Host=localhost;Database=fitnessclub";
        var options = new DbContextOptionsBuilder<FitnessClubContext>().UseNpgsql(new NpgsqlConnectionStringBuilder(connection)
        {
            Timezone = ClubTimeProvider.TimeZoneId
        }.ConnectionString);
        return new FitnessClubContext(options.Options);
    }
}
