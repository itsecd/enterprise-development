using FitnessClub.Infrastructure.EfCore.Persistence;
using FitnessClub.Infrastructure.EfCore.Seeding;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.DependencyInjection;

var builder = Host.CreateApplicationBuilder(args);

builder.AddServiceDefaults();

builder.AddMySqlDbContext<FitnessClubDbContext>(
    "fitnessclub-db",
    configureDbContextOptions: options =>
        options.UseFitnessClubSeeding());

var host = builder.Build();
await using var scope = host.Services.CreateAsyncScope();
var dbContext = scope.ServiceProvider.GetRequiredService<FitnessClubDbContext>();
await dbContext.Database.MigrateAsync();
