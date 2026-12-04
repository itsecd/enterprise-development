
using FitnessClub.Application.Services;
using FitnessClub.Api;
using FitnessClub.Infrastructure.PostgreSql;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using FitnessClub.Domain;
using FitnessClub.Domain.Interfaces;
using FitnessClub.Infrastructure.PostgreSql.Repositories;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddOpenApi();

builder.Services.AddHealthChecks();
builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<ApiExceptionHandler>();
builder.Services.AddSingleton<TimeProvider, ClubTimeProvider>();

// База данных и репозитории.
var connection = builder.Configuration.GetConnectionString("fitnessclub")
    ?? throw new InvalidOperationException("Укажите строку подключения к базе fitnessclub.");
builder.Services.AddDbContext<FitnessClubContext>(options => options.UseNpgsql(new NpgsqlConnectionStringBuilder(connection)
{
    Timezone = ClubTimeProvider.TimeZoneId
}.ConnectionString));
builder.Services.AddScoped(typeof(IRepository<>), typeof(PostgreSqlRepository<>));

// Сервисы.
builder.Services.AddScoped<ClientService>();
builder.Services.AddScoped<TrainerService>();
builder.Services.AddScoped<SpecializationService>();
builder.Services.AddScoped<GymService>();
builder.Services.AddScoped<TrainingSessionService>();

var app = builder.Build();

await using (var scope = app.Services.CreateAsyncScope())
{
    var context = scope.ServiceProvider.GetRequiredService<FitnessClubContext>();
    await context.Database.MigrateAsync();
}

app.UseExceptionHandler();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapHealthChecks("/health");
app.MapControllers();

app.Run();
