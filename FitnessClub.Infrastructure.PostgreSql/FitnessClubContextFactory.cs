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
        var connectionString = new NpgsqlConnectionStringBuilder(connection)
        {
            Timezone = ClubTimeProvider.TimeZoneId
        }.ConnectionString;
        var options = new DbContextOptionsBuilder<FitnessClubContext>()
            .UseNpgsql(connectionString)
            .UseSnakeCaseNamingConvention();
        return new FitnessClubContext(options.Options);
    }
}
