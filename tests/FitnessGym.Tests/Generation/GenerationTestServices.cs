using FitnessGym.Api.Extensions;
using FitnessGym.Contracts.Interfaces;
using FitnessGym.Infrastructure.PostgreSql;
using FitnessGym.Infrastructure.PostgreSql.Generation;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace FitnessGym.Tests.Generation;

internal static class GenerationTestServices
{
    public static ServiceProvider Create(string connectionString)
    {
        var services = new ServiceCollection();
        services.AddDbContext<FitnessGymDbContext>(options => options.UseNpgsql(connectionString,
            postgres => postgres.EnableRetryOnFailure()));
        services.AddPostgreSqlRepositories();
        services.AddApplicationServices();
        services.AddScoped<IGeneratedDataImporter, PostgreSqlGeneratedDataImporter>();
        return services.BuildServiceProvider(validateScopes: true);
    }
}
