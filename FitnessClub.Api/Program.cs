
using FitnessClub.Api;
using FitnessClub.Application.Services;
using FitnessClub.Domain;
using FitnessClub.Domain.Interfaces;
using FitnessClub.Infrastructure.Kafka;
using FitnessClub.Infrastructure.PostgreSql;
using FitnessClub.Infrastructure.PostgreSql.Repositories;
using FitnessClub.ServiceDefaults;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

builder.AddServiceDefaults();
builder.Services.AddControllers();
builder.Services.AddOpenApi();

builder.Services.AddHealthChecks();
builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<ApiExceptionHandler>();
builder.Services.AddSingleton<TimeProvider, ClubTimeProvider>();

builder.AddNpgsqlDbContext<FitnessClubContext>("fitnessclub",
    settings =>
    {
        var connection = settings.ConnectionString
            ?? throw new InvalidOperationException("Укажите строку подключения к базе fitnessclub.");
        settings.ConnectionString = new NpgsqlConnectionStringBuilder(connection)
        {
            Timezone = ClubTimeProvider.TimeZoneId
        }.ConnectionString;
    },
    options => options.UseSnakeCaseNamingConvention());
builder.Services.AddScoped(typeof(IRepository<>), typeof(PostgreSqlRepository<>));

builder.Services.AddScoped<IClientService, ClientService>();
builder.Services.AddScoped<ITrainerService, TrainerService>();
builder.Services.AddScoped<ISpecializationService, SpecializationService>();
builder.Services.AddScoped<IGymService, GymService>();
builder.Services.AddScoped<ITrainingSessionService, TrainingSessionService>();
builder.AddTrainingSessionConsumer();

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
